using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField]
    private AudioClip[] _audioClip;
    [SerializeField]
    private AudioSource _audioSource;

    protected virtual void OnEnable()
    {
        if (_audioSource == null)
        {
            _audioSource = GetComponent<AudioSource>();
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        Destroy(this.gameObject, 3f);

        _audioSource.clip = _audioClip[Random.Range(0, _audioClip.Length)];
        _audioSource.Play();
    }
}
