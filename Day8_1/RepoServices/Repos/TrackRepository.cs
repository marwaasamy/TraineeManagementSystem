using Day8_1.Models;
using Day8_1.Repos.Interfaces;

namespace Day8_1.RepoServices.Repos
{
    public class TrackRepository : ITrackRepository
    {
       private readonly AppDbContext _context;

        public TrackRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddTrack(Track track)
        {
            if (track != null)
            {
                _context.Tracks.Add(track);
                _context.SaveChanges();
            }
        }

        public void DeleteTrack(int id)
        {
            var track = _context.Tracks.FirstOrDefault(t => t.Id == id);
            if(track != null)
            {
                _context.Tracks.Remove(track);
                _context.SaveChanges();
            }
        }

        public List<Track> GetAllTracks()
        {
           return _context.Tracks.ToList();
        }

        public Track GetTrackById(int id)
        {
            return _context.Tracks.FirstOrDefault(t => t.Id == id);
        }

        public void UpdateTrack(Track track)
        {
            if (track != null)
            {
                var updatedTrack = _context.Tracks.FirstOrDefault(t=>t.Id== track.Id);
                updatedTrack.Name= track.Name;
                updatedTrack.Description= track.Description;

                _context.SaveChanges();
            }
        }
    }
}
