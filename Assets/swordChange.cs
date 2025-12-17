using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class swordChange : MonoBehaviour
{
[SerializeField] Sprite GFX;

public void setGFX(Sprite gfx)
    {
        this.GFX = gfx;
    }
}
