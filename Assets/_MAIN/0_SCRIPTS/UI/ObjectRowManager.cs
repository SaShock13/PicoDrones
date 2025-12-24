using System.Collections.Generic;
using UnityEngine;


using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjectRowManager : MonoBehaviour
{
    [Header("Настройки ряда")]
    public List<GameObject> allObjects = new List<GameObject>();
    public int visibleObjectsCount = 5;
    public float spacing = 2f;
    public float transitionSpeed = 5f;
    public bool circularScrolling = true; // Бесконечное круговое перелистывание

    [Header("Родительские трансформы")]
    public Transform objectsContainer;
    public Transform visibleObjectsParent;

    [Header("UI элементы")]
    public Text pageText;
    public GameObject leftArrow;
    public GameObject rightArrow;

    private int currentPage = 0;
    private int previousPage = 0;
    private List<GameObject> visibleObjects = new List<GameObject>();
    private List<Vector3> targetPositions = new List<Vector3>();
    private bool isAnimating = false;

    void Start()
    {
        InitializeObjects();
        UpdateVisibleObjects();
        
    }
    private void ReadDebugInput()
    {

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            PreviousPage();
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            NextPage();
        }


    }

    void Update()
    {
        AnimateObjects();
        ReadDebugInput();
    }

    void InitializeObjects()
    {
        if (objectsContainer == null)
        {
            GameObject container = new GameObject("ObjectsContainer");
            objectsContainer = container.transform;
            objectsContainer.SetParent(transform);
        }

        if (visibleObjectsParent == null)
        {
            GameObject visibleParent = new GameObject("VisibleObjects");
            visibleObjectsParent = visibleParent.transform;
            visibleObjectsParent.SetParent(transform);
        }

        foreach (var obj in allObjects)
        {
            if (obj != null)
            {
                obj.transform.SetParent(objectsContainer);
                obj.SetActive(false);
            }
        }
    }

    public void NextPage()
    {

        Debug.Log($"Next {this}");
        if (isAnimating) return;

        previousPage = currentPage;

        if (circularScrolling)
        {
            // Круговое перелистывание
            currentPage = (currentPage + 1) % GetTotalPages();
        }
        else
        {
            // Обычное перелистывание с ограничениями
            int maxPage = GetTotalPages() - 1;
            if (currentPage < maxPage)
            {
                currentPage++;
            }
        }

        UpdateVisibleObjects();
    }

    public void PreviousPage()
    {
        if (isAnimating) return;

        previousPage = currentPage;

        if (circularScrolling)
        {
            // Круговое перелистывание
            currentPage = (currentPage - 1 + GetTotalPages()) % GetTotalPages();
        }
        else
        {
            // Обычное перелистывание с ограничениями
            if (currentPage > 0)
            {
                currentPage--;
            }
        }

        UpdateVisibleObjects();
    }

    public void GoToPage(int page)
    {
        if (isAnimating) return;

        previousPage = currentPage;

        if (circularScrolling)
        {
            currentPage = page % GetTotalPages();
        }
        else
        {
            int maxPage = GetTotalPages() - 1;
            currentPage = Mathf.Clamp(page, 0, maxPage);
        }

        UpdateVisibleObjects();
    }

    void UpdateVisibleObjects()
    {
        isAnimating = true;
        visibleObjects.Clear();
        targetPositions.Clear();

        // Получаем индексы объектов для текущей страницы
        List<int> objectIndices = GetObjectIndicesForPage(currentPage);

        for (int i = 0; i < objectIndices.Count; i++)
        {
            int objectIndex = objectIndices[i];
            if (objectIndex >= 0 && objectIndex < allObjects.Count && allObjects[objectIndex] != null)
            {
                GameObject obj = allObjects[objectIndex];
                obj.SetActive(true);
                obj.transform.SetParent(visibleObjectsParent);

                // Вычисляем целевую позицию
                float xPos = (i - (objectIndices.Count - 1) * 0.5f) * spacing;
                Vector3 targetPos = new Vector3(xPos, 0, 0);

                visibleObjects.Add(obj);
                targetPositions.Add(targetPos);

                // Устанавливаем начальную позицию для анимации
                Vector3 startPos = CalculateStartPosition(targetPos, previousPage, currentPage);
                obj.transform.localPosition = startPos;
            }
        }

        // Скрываем все объекты которые не видны на текущей странице
        for (int i = 0; i < allObjects.Count; i++)
        {
            if (allObjects[i] != null && !objectIndices.Contains(i))
            {
                allObjects[i].SetActive(false);
                allObjects[i].transform.SetParent(objectsContainer);
            }
        }

        UpdateUI();
    }

    List<int> GetObjectIndicesForPage(int page)
    {
        List<int> indices = new List<int>();

        if (circularScrolling && allObjects.Count > 0)
        {
            // Круговое получение индексов
            for (int i = 0; i < visibleObjectsCount; i++)
            {
                int objectIndex = (page * visibleObjectsCount + i) % allObjects.Count;
                indices.Add(objectIndex);
            }
        }
        else
        {
            // Обычное получение индексов
            int startIndex = page * visibleObjectsCount;
            int endIndex = Mathf.Min(startIndex + visibleObjectsCount, allObjects.Count);

            for (int i = startIndex; i < endIndex; i++)
            {
                indices.Add(i);
            }
        }

        return indices;
    }

    Vector3 CalculateStartPosition(Vector3 targetPos, int fromPage, int toPage)
    {
        if (circularScrolling)
        {
            // Для кругового перелистывания определяем направление
            int totalPages = GetTotalPages();
            int forwardDistance = (toPage - fromPage + totalPages) % totalPages;
            int backwardDistance = (fromPage - toPage + totalPages) % totalPages;

            if (forwardDistance <= backwardDistance)
            {
                // Движение вперед - объекты прилетают справа
                return new Vector3(targetPos.x + spacing * visibleObjectsCount, targetPos.y, targetPos.z);
            }
            else
            {
                // Движение назад - объекты прилетают слева
                return new Vector3(targetPos.x - spacing * visibleObjectsCount, targetPos.y, targetPos.z);
            }
        }
        else
        {
            // Обычная логика
            if (fromPage < toPage)
            {
                return new Vector3(targetPos.x + spacing * visibleObjectsCount, targetPos.y, targetPos.z);
            }
            else if (fromPage > toPage)
            {
                return new Vector3(targetPos.x - spacing * visibleObjectsCount, targetPos.y, targetPos.z);
            }
            else
            {
                return targetPos;
            }
        }
    }

    void AnimateObjects()
    {
        if (!isAnimating) return;

        bool allInPlace = true;

        for (int i = 0; i < visibleObjects.Count; i++)
        {
            if (visibleObjects[i] != null)
            {
                Vector3 currentPos = visibleObjects[i].transform.localPosition;
                Vector3 targetPos = targetPositions[i];

                visibleObjects[i].transform.localPosition = Vector3.Lerp(
                    currentPos,
                    targetPos,
                    Time.deltaTime * transitionSpeed
                );

                if (Vector3.Distance(currentPos, targetPos) > 0.01f)
                {
                    allInPlace = false;
                }
            }
        }

        if (allInPlace)
        {
            isAnimating = false;
            // После завершения анимации точно устанавливаем позиции
            for (int i = 0; i < visibleObjects.Count; i++)
            {
                if (visibleObjects[i] != null)
                {
                    visibleObjects[i].transform.localPosition = targetPositions[i];
                }
            }
        }
    }

    void UpdateUI()
    {
        if (pageText != null)
        {
            int totalPages = GetTotalPages();
            pageText.text = $"{currentPage + 1}/{totalPages}";
        }

        if (leftArrow != null)
        {
            if (circularScrolling)
            {
                leftArrow.SetActive(allObjects.Count > visibleObjectsCount);
            }
            else
            {
                leftArrow.SetActive(currentPage > 0);
            }
        }

        if (rightArrow != null)
        {
            if (circularScrolling)
            {
                rightArrow.SetActive(allObjects.Count > visibleObjectsCount);
            }
            else
            {
                int maxPage = GetTotalPages() - 1;
                rightArrow.SetActive(currentPage < maxPage);
            }
        }
    }

    // Методы для UI кнопок
    public void UI_NextPage()
    {
        NextPage();
    }

    public void UI_PreviousPage()
    {
        PreviousPage();
    }

    // Получить информацию о текущей странице
    public int GetCurrentPage()
    {
        return currentPage;
    }

    public int GetTotalPages()
    {
        if (circularScrolling)
        {
            // Для кругового перелистывания всегда есть хотя бы одна страница
            return Mathf.Max(1, Mathf.CeilToInt((float)allObjects.Count / visibleObjectsCount));
        }
        else
        {
            return Mathf.CeilToInt((float)allObjects.Count / visibleObjectsCount);
        }
    }

    // Добавить объект в коллекцию
    public void AddObject(GameObject newObject)
    {
        if (newObject != null)
        {
            allObjects.Add(newObject);
            newObject.transform.SetParent(objectsContainer);
            newObject.SetActive(false);
            UpdateUI();
        }
    }

    // Удалить объект из коллекции
    public void RemoveObject(GameObject objectToRemove)
    {
        if (allObjects.Contains(objectToRemove))
        {
            allObjects.Remove(objectToRemove);
            if (visibleObjects.Contains(objectToRemove))
            {
                visibleObjects.Remove(objectToRemove);
            }
            UpdateVisibleObjects();
        }
    }

    // Включить/выключить круговое перелистывание
    public void SetCircularScrolling(bool enabled)
    {
        circularScrolling = enabled;
        UpdateUI();
    }

    // Для отладки
    void OnGUI()
    {
        if (Debug.isDebugBuild)
        {
            GUI.Label(new Rect(10, 30, 300, 20), $"Current Page: {currentPage}, Previous: {previousPage}");
            GUI.Label(new Rect(10, 50, 300, 20), $"Circular: {circularScrolling}, Total Objects: {allObjects.Count}");
            GUI.Label(new Rect(10, 70, 300, 20), $"Visible: {visibleObjects.Count}/{visibleObjectsCount}");
        }
    }
}