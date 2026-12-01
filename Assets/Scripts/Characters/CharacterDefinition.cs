using UnityEngine;

namespace OazukeDog.Characters
{
    [CreateAssetMenu(
        fileName = "CharacterDefinition",
        menuName = "OazukeDog/Character Definition")]
    public sealed class CharacterDefinition : ScriptableObject
    {
        [SerializeField] private string characterId = "character";
        [SerializeField] private string displayName = "キャラクター";
        [SerializeField] private Color placeholderColor = Color.white;

        public string CharacterId => characterId;
        public string DisplayName => displayName;
        public Color PlaceholderColor => placeholderColor;
    }
}
