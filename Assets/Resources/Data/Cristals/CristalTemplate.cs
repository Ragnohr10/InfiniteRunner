using UnityEngine;

namespace Components.Data
{
    [CreateAssetMenu(menuName = "Data/CristalTemplate")]
    public class CristalTemplate : ScriptableObject
    {
        [SerializeField] private GameObject _cristalPrefab;
        [SerializeField] private Material _cristalColorMaterial;
        public GameObject CristalPrefab => _cristalPrefab;
        public Material CristalColorMaterial => _cristalColorMaterial;
    }


    public class CristalCreator : MonoBehaviour
    {
        private void CreateCristal(CristalTemplate template)
        {
            GameObject cristal = Instantiate(template.CristalPrefab);
            cristal.GetComponent<Renderer>().material = template.CristalColorMaterial;
        }
    }
}
