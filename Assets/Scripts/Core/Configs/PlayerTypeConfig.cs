using UnityEngine;

namespace Core.Configs
{
    [CreateAssetMenu(menuName = "Configs/PlayerTypeConfig")]
    public class PlayerTypeConfig : ScriptableObject
    {
        [field: SerializeField] public PlayerType TypeOfPlayer { get; private set; } = PlayerType.Default;
        [field: SerializeField] public Color ColorOfType { get; private set; } = Color.white;
        
        [field: SerializeField] public Vector2 Size { get; private set; } = Vector2.one;
    }
}