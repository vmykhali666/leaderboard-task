using UnityEngine;
using UnityEngine.Serialization;

namespace UI.Root
{
    public class RootUI : MonoBehaviour, IRootUI
    {
        [field: FormerlySerializedAs("<PopupContainer>k__BackingField")] [field: SerializeField] public Transform PopupsContainer { get; private set; }
    }
}