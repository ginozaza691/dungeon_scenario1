using UnityEngine;

public class AnimationSound : MonoBehaviour
{
    public AudioSource audioSource; // ลาก Audio Source ตัวเองมาใส่ช่องนี้ใน Inspector

    // ฟังก์ชันนี้แหละที่เราจะให้ Animation เรียกใช้
    public void PlayDeadSound() 
    {

        if (audioSource != null)
        {
            Debug.Log("Audio");
            audioSource.Play();
        }
    }
}