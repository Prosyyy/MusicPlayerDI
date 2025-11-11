namespace MusicPlayerDI
{
    public class MusicPlayer
    {
        private readonly ILogger _logger;
        private readonly IMusic _music;

        // Конструктор получает зависимости через внедрение
        public MusicPlayer(ILogger logger, IMusic music)
        {
            _logger = logger;
            _music = music;
        }

        public void PlayMusic()
        {
            string genre = _music.GetGenre();
            _logger.Log($"Playing {genre} music...");
        }
    }
}