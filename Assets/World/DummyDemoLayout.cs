using System;
using System.Collections.Generic;
using UnityEngine;

namespace MirimAPT.World
{
    // Stable scene references let the builder update its own objects in place.
    // User objects may have the same names, or be children of generated objects.
    [DisallowMultipleComponent]
    public sealed class DummyDemoLayout : MonoBehaviour
    {
        [Serializable]
        public class Entry
        {
            public string key;
            public Transform node;
        }

        [HideInInspector] public List<Entry> entries = new List<Entry>();
    }
}
