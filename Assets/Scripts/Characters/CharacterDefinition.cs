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
        [SerializeField] private Sprite portrait;
        [SerializeField] private RuntimeAnimatorController animatorController;

        public string CharacterId => characterId;
        public string DisplayName => displayName;
        public Color PlaceholderColor => placeholderColor;
        public Sprite Portrait => portrait;
        public RuntimeAnimatorController AnimatorController => animatorController;
    }
}
