using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonSounds : MonoBehaviour
{
    [SerializeField]
    private AudioSource _audioSource;

    public void onClickPlay()
    {
        _audioSource.Play();
    }
}
