using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LoopBackgroundMusic : MonoBehaviour
{
    private AudioSource m_AudioSource;
    public List<AudioClip> audioList;
    private int currentAudioIndex = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_AudioSource = GetComponent<AudioSource>();
        m_AudioSource.clip = audioList[0];
        m_AudioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (!m_AudioSource.isPlaying)
        {
            currentAudioIndex++;
            if(currentAudioIndex >= audioList.Count)
            {
                currentAudioIndex = 0;
            }
            m_AudioSource.clip = audioList[currentAudioIndex];
            m_AudioSource.Play();
        }
    }
}
