namespace Arsiv.Entities
{
    public class Video : MedyaOgesi
    {
        public TimeSpan Sure { get; set; }

        public override MedyaTuru Tur => MedyaTuru.Video;

        public override string BilgiOzeti()
            => $"Video: {Baslik} ({Sure:mm\\:ss}, {BoyutMetni()})";
    }
}