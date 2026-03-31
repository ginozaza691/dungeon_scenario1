using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class shop : MonoBehaviour
{
    [SerializeField] private TMP_InputField tMP_Text;

    public void SendQuantity() 
    {
    
        int myNumber;
        bool isSuccess = int.TryParse(tMP_Text.text.Trim(), out myNumber);
        Debug.Log(isSuccess);
        if (isSuccess && myNumber > 0)
        {
            Debug.Log($"กำลังส่งคำสั่งซื้อยาจำนวน: {myNumber} ขวด");
            HealthPotionManager.Instance.buyHealthPotion(myNumber);
        }
        else
        {
            Debug.LogWarning("⚠️ จำนวนที่ระบุไม่ถูกต้อง (อาจจะว่างเปล่า ไม่ใช่ตัวเลข หรือน้อยกว่า 1)");
        }
    }
}