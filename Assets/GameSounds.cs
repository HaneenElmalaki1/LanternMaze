using UnityEngine;

public class GameSounds : MonoBehaviour
{
    public int crystalsNeeded = 5;
    public float exitX = 61.5f;

    AudioSource source;
    AudioClip pickupSound;
    AudioClip gateSound;
    AudioClip winSound;
    AudioClip loseSound;
    Transform player;

    int lastCount;
    bool gatePlayed = false;
    bool endPlayed = false;

    void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;

        // Each sound is a short list of notes (frequencies in Hz)
        pickupSound = MakeSound("Pickup", new float[] { 880f, 1320f }, 0.1f);
        gateSound = MakeSound("Gate", new float[] { 110f, 130f, 150f, 175f, 200f }, 0.45f);
        winSound = MakeSound("Win", new float[] { 523f, 659f, 784f, 1047f }, 0.2f);
        loseSound = MakeSound("Lose", new float[] { 392f, 311f, 233f }, 0.35f);

        GameObject playerObject = GameObject.Find("Player");
        if (playerObject != null) player = playerObject.transform;

        lastCount = CrystalPickup.collected;
    }

    void Update()
    {
        if (CrystalPickup.collected > lastCount)
        {
            source.PlayOneShot(pickupSound);
        }
        lastCount = CrystalPickup.collected;

        if (!gatePlayed && CrystalPickup.collected >= crystalsNeeded)
        {
            gatePlayed = true;
            source.PlayOneShot(gateSound);
        }

        // The end screen stops time, so this tells us the game is over
        if (!endPlayed && Time.timeScale == 0f && player != null)
        {
            endPlayed = true;
            bool won = player.position.x > exitX;
            source.PlayOneShot(won ? winSound : loseSound);
        }
    }

    AudioClip MakeSound(string soundName, float[] notes, float noteLength)
    {
        int rate = 44100;
        int samplesPerNote = (int)(rate * noteLength);
        float[] data = new float[samplesPerNote * notes.Length];

        for (int n = 0; n < notes.Length; n++)
        {
            for (int i = 0; i < samplesPerNote; i++)
            {
                float time = (float)i / rate;
                float fade = 1f - (float)i / samplesPerNote;
                data[n * samplesPerNote + i] = Mathf.Sin(2f * Mathf.PI * notes[n] * time) * fade * 0.5f;
            }
        }

        AudioClip clip = AudioClip.Create(soundName, data.Length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}