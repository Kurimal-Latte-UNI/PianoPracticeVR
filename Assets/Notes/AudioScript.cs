using UnityEngine;

public class AudioScript : MonoBehaviour
{
    
    public AudioClip audioClip;

    public void PlaySound()
    {
        AudioSource.PlayClipAtPoint(audioClip, transform.position, 1f);
    }




    void Start()
    {
        
    }


    
    // Update is called once per frame
    void Update()
    {
        
    }
}
