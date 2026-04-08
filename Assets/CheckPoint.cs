using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{

    [SerializeField]
    private AudioClip CheckPointSE;
    private LevelManager levelManager;

    private void Awake()
    {
        levelManager = GetComponentInParent<LevelManager>();
    }


    private void OnTriggerEnter(Collider other)
    {
        AudioSource.PlayClipAtPoint(CheckPointSE, other.gameObject.transform.position);
        levelManager.LoadCheckPoint();

    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
