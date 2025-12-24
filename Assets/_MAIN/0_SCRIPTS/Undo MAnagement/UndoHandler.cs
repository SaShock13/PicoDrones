using System.Collections.Generic;
using UnityEngine;

public class UndoHandler :MonoBehaviour
{
    private const int MaxSize = 10;
    private readonly LinkedList<ICommand> _undoStack = new LinkedList<ICommand>();
    private readonly LinkedList<ICommand> _redoStack = new LinkedList<ICommand>();

    public void ExecuteCommand(ICommand cmd)
    {

        //Debug.Log($"ExecuteCommand {this}");
        // Выполняем команду
        cmd.Execute();
        // Добавляем в undo-стек
        _undoStack.AddLast(cmd);
        if (_undoStack.Count > MaxSize)
            _undoStack.RemoveFirst();
        // Любые новые команды сбрасывают redo-историю
        _redoStack.Clear();
    }

    public void Undo()  // todo добавить, если обьект был инстанциирован предыдущей командой -удалять!!
    {

        //Debug.Log($"Undo method {this}");
        if (_undoStack.Count == 0) return;
        var cmd = _undoStack.Last.Value;
        _undoStack.RemoveLast();
        cmd.Undo();
        _redoStack.AddLast(cmd);
        if (_redoStack.Count > MaxSize)
            _redoStack.RemoveFirst();
    }

    public void Redo()
    {
        if (_redoStack.Count == 0) return;
        var cmd = _redoStack.Last.Value;
        _redoStack.RemoveLast();
        cmd.Redo();  // или cmd.Redo() если отдельно
        _undoStack.AddLast(cmd);
        if (_undoStack.Count > MaxSize)
            _undoStack.RemoveFirst();
    }

    public bool CanUndo => _undoStack.Count > 0;
    public bool CanRedo => _redoStack.Count > 0;

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.Z))
        {
            Undo();
        }
        if (Input.GetKeyUp(KeyCode.X))
        {
            Redo();
        }
    }
}
