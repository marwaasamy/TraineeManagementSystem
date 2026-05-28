using Day8_1.Models;

namespace Day8_1.Repos.Interfaces
{
    public interface ITrackRepository
    {
        public List<Track> GetAllTracks();
        public Track GetTrackById(int id);

        public void AddTrack(Track track);

        public void UpdateTrack(Track track);

        public void DeleteTrack(int id);
    }
}
