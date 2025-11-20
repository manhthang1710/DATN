// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("jY8DwcDB8aXwoiez0pTgeiEMdp+jvy2x/B3GqGGdHUHkoVMmV1ZO14XPkE+7MjSLRzFDWyOQCkEJpE6ffb81mts5ywvkVJMmpMZq6CP4i1ufir9e9kxST5l+FNMPU+2N6LTFrIMvkUTH8HTEHrJ07lXiudYdZhOMEZKck6MRkpmREZKSk1dBqPS/VATUb1ZN6HISIntwHKGT13cv3EpPD3pcBNfKFXhi7sq7g3+/cfByyFBa68XYvNvtesbN4eYl0lVSTCXUb4IOsyrrwOJrIjwwv6UV/0EIH7yF5UwgDI5XcC8HxoPeD7oCv0F/waBXqgm623J2vSD7h8Vd2e3B9fqnAvOjEZKxo56VmrkV2xVknpKSkpaTkAvkmHk/XxLXmJGQkpOS");
        private static int[] order = new int[] { 12,2,10,3,4,8,10,13,13,10,11,11,13,13,14 };
        private static int key = 147;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
