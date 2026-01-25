using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EventSignalHub
{
    public static class Inventory
    {
        //View
        public static Action<int> OnViewDetail;
        public static Action<int> OnUseItem;
        public static Action<int> OnUnuseItem;

        //Model
        public static Action<int> OnInventoryChange;
    }

    public static class Stat
    {
        //View
        public static Action<int> OnChaSwitch;
        public static Action<GameObject, int> OnNewChaInstantiate;

        //Model
        public static Action OnStatChange;
        public static Action OnPlayerDie;
        public static Action<GameObject, Vector2, int> OnCharacterSpawn;
    }
}
