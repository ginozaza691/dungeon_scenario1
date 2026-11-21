using UnityEngine;

public class AnimationSound : MonoBehaviour
{
    public AudioSource[] audioSource; // ลาก Audio Source ตัวเองมาใส่ช่องนี้ใน Inspector

    // ฟังก์ชันนี้แหละที่เราจะให้ Animation เรียกใช้
    public void PlayDeadSound() 
    {

        if (audioSource != null)
        {
        for (int i = 0; i < audioSource.Length; i++){
            audioSource[i].Play();}
        }
    }
}