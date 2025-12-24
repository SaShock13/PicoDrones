using UnityEngine;

public class ChangeColorCommand : ICommand
{
    private Renderer renderer;
    private Color previousColor;
    private Color newColor;
        MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();

    public ChangeColorCommand(Renderer renderer, Color newColor)
    {
        this.renderer = renderer;  // todo Переделать на PropertyBlock
        this.previousColor = renderer.material.GetColor("_BaseColor"); 
        this.newColor = newColor;

    }

    public void Execute()
    {
        //renderer.material.color = newColor;
        renderer.GetPropertyBlock(materialPropertyBlock);
        materialPropertyBlock.SetColor("_BaseColor", newColor);
        renderer.SetPropertyBlock(materialPropertyBlock);

        //Debug.Log($"renderer.material.color = newColor; {this}");
    }

    public void Redo()
    {
        Execute();
    }

    public void Undo()
    {
        //renderer.material.color = previousColor;
        renderer.GetPropertyBlock(materialPropertyBlock);
        materialPropertyBlock.SetColor("_BaseColor", previousColor);
        renderer.SetPropertyBlock(materialPropertyBlock);
    }

}
