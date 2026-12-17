using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class AudioManager : MonoBehaviour
{
        [SerializeField] private AudioClip trainSound;
        [SerializeField] private float volume = 1f;

        private void Awake()
        {

        }

        public void PlayTrainSound() {
                GameObject soundObject =new GameObject("TrainSoundObject");

                AudioSource source =
                        soundObject.AddComponent<AudioSource>();

                source.clip = trainSound;
                source.volume = volume;
                source.spatialBlend = 0f;
                source.Play();

                Destroy(soundObject, trainSound.length);
        }
}