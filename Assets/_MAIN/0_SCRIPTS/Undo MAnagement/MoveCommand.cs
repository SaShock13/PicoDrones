using UnityEngine;

public class MoveCommand : ICommand
{
    private Transform _transformToMove;
    private Vector3 _fromPosition;
    private Quaternion _fromRotation;
    private Vector3 _fromScale;
    private Transform _fromParent;

    private Vector3 _toPosition;
    private Quaternion _toRotation;
    private Vector3 _toScale;
    private Transform _toParent;

    public MoveCommand(Transform transformToMove, Vector3 fromPosition , Quaternion fromRotation,Vector3 fromScale,Transform fromParent, 
        Vector3 toPosition, Quaternion toRotation, Vector3 toScale, Transform toParent)
    {

        //Debug.Log($"MoveCommand Constructyor {this}");
        _transformToMove = transformToMove;
        _fromPosition = fromPosition;
        _fromRotation = fromRotation;
        _fromScale = fromScale;
        _fromParent = fromParent;

        _toPosition = toPosition;
        _toRotation = toRotation;
        _toScale = toScale;
        _toParent = toParent;
    }

    public void Execute()
    {

        //Debug.Log($"Execute {this}");
        //_transformToMove.position = _toPosition;
        //_transformToMove.rotation = _toRotation;
        //_transformToMove.localScale = _toScale;
        //_transformToMove.parent = _toParent;
    }

    public void Redo()
    {
        _transformToMove.position = _toPosition;
        _transformToMove.rotation = _toRotation;
        _transformToMove.localScale = _toScale;
        _transformToMove.parent = _toParent;
    }

    public void Undo()
    {
        _transformToMove.position = _fromPosition;
        _transformToMove.rotation = _fromRotation;
        _transformToMove.localScale = _fromScale;
        _transformToMove.parent = _fromParent;
    }
}
