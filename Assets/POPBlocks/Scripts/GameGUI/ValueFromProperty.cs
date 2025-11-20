

using System;
using System.Reflection;
using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI
{
    public class ValueFromProperty : MonoBehaviour
    {
        public MonoBehaviour instanceObject;
        public string propertyPath;
        public string extraText;
        public bool update;
        private void Start()
        {
            GetComponent<TextMeshProUGUI>().text = extraText + " " + GetDeepPropertyValue(instanceObject, propertyPath).ToString();

        }

        private void Update()
        {
            if(update)
                GetComponent<TextMeshProUGUI>().text = extraText + " " + GetDeepPropertyValue(instanceObject, propertyPath).ToString();
        }

        public object GetDeepPropertyValue(object instance, string path){
            var pp = path.Split('.');
            Type t = instance.GetType();
            foreach(var prop in pp){
                FieldInfo propInfo = t.GetField(prop);
                if(propInfo != null){
                    instance = propInfo.GetValue(instance);
                }else throw new ArgumentException("Properties path is not correct");
            }
            return instance;
        }
    }
}