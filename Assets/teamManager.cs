using System.Collections.Generic;
using UnityEngine;

public class TeamManager : MonoBehaviour
{
    public static TeamManager Instance;

    // เก็บ Index ของตัวละครที่ถูกเลือก (อ้างอิงจากลำดับใน allplayerspawner)
    public List<int> selectedCharacterIDs = new List<int>(); 
    private void Awake() {
        Instance = this;
    }

    // ฟังก์ชันสำหรับหน้า UI ตอนผู้เล่นกดเลือกตัวละครใส่ทีม
    public void SelectCharacter(int characterIndex)
    {
        // สมมติว่าทีมจำกัดที่ 4 ตัว
        if (selectedCharacterIDs.Count < 4 && !selectedCharacterIDs.Contains(characterIndex))
        {
            selectedCharacterIDs.Add(characterIndex);
        }
    }

    public void ClearTeam()
    {
        selectedCharacterIDs.Clear();
    }
}