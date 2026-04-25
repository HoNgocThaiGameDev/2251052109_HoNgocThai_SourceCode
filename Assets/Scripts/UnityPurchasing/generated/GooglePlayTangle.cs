// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("T4VzviqhSdEw2HDJkNVBB4tOWjL5EcSW+nV3rm4OuvShK9M0Mt/gwMRHSUZ2xEdMRMRHR0aV7G0Bdh+PFgaEAIvjSaGjvXO+RjBTAQNEkFlh03C0SqVFRY8ylQ0gwN6IMH/QvVd8K0JI6Uw+ANKqWKylMnrHFmmzwIbaaDKwT02TnGEB8pS8a/KvgKPRHLNiFZKMPuBeJ6Hd9oqfV0Yf4lYjPZX15vQezDtA6W7OvlawFaLTyVjxR3FkhFUFytulLled0BFxJoismVJjO2+bE4/26LEMmGp9UgSY+KobERn2X3xOXdpQ7b4xp2ubCXTldsRHZHZLQE9swA7AsUtHR0dDRkWTEDPjdU7wWJ+CvaxjUqLkbT4zSfG4cFBQYegGQ0RFR0ZH");
        private static int[] order = new int[] { 7,11,11,3,11,10,8,11,12,12,12,12,12,13,14 };
        private static int key = 70;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
