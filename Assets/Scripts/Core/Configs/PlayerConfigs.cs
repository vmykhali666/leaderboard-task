using System.Linq;
using UnityEngine;

namespace Core.Configs
{
    [CreateAssetMenu(menuName = "Configs/PlayerConfigs")]
    public class PlayerConfigs : ScriptableObject
    {
        [SerializeField] private PlayerTypeConfig[] m_PlayerTypeConfigs;

        public Color GetColor(PlayerType type)
        {
            foreach (var config in m_PlayerTypeConfigs)
            {
                if (config.TypeOfPlayer == type)
                {
                    return config.ColorOfType;
                }
            }

            return Color.white;
        }

        public PlayerTypeConfig GetConfig(PlayerType type)
        {
            return m_PlayerTypeConfigs.FirstOrDefault(x => x.TypeOfPlayer == type);
        }
    }
}