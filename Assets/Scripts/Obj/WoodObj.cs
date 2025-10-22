using UnityEngine;

public class WoodObj : MonoBehaviour,IPool
{
    public bool IsGenericUse { get ; set ; }
    [SerializeField] private GameObject _beforeCut;
    [SerializeField] private GameObject _afterCut;
    [SerializeField] private Transform _startPos;
    [SerializeField] private Transform _endPos;
    public Transform StartPos => _startPos;
    public Transform EndPos => _endPos;
    public void Init() 
    {
        _beforeCut.SetActive(true);
        _afterCut.SetActive(false);
    }
    public void CutWood() 
    {
        _beforeCut.SetActive(false);
        _afterCut.SetActive(true);
    }
    public void OnRelease()
    {
       gameObject.SetActive(false);
    }

    public void OnReuse()
    {
        gameObject.SetActive(true);
    }
}
