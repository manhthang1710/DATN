

using UnityEngine;

namespace POPBlocks.Scripts.GameGUI.BonusSpin
{
	/// <summary>
	/// Wheel tongue collision sound effect
	/// </summary>
	public class Tongue : MonoBehaviour
	{
		public AudioClip clip;
		private AudioSource auSource;

		private void Awake()
		{
			auSource = GetComponent<AudioSource>();
		}

		private void OnCollisionEnter2D(Collision2D other)
		{
			auSource.Play();

		}
	}
}
