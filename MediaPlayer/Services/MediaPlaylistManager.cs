using System.Collections.Generic;
using System.Linq;

namespace Player.Services
{
    public class MediaPlaylistManager
    {
        private List<string> _files = new List<string>();
        private int _currentIndex = -1;

        public IReadOnlyList<string> Files => _files.AsReadOnly();
        public int CurrentIndex => _currentIndex;
        public string? CurrentFile => _currentIndex >= 0 && _currentIndex < _files.Count ? _files[_currentIndex] : null;
        public int Count => _files.Count;
        public bool HasNext => _currentIndex < _files.Count - 1;
        public bool HasPrevious => _currentIndex > 0;

        public void AddFile(string filePath)
        {
            if (!_files.Contains(filePath))
            {
                _files.Add(filePath);
            }
        }

        public void SetFiles(IEnumerable<string> files)
        {
            _files = new List<string>(files);
            _currentIndex = _files.Count > 0 ? 0 : -1;
        }

        public void SetCurrentFile(string filePath)
        {
            var index = _files.IndexOf(filePath);
            if (index >= 0)
            {
                _currentIndex = index;
            }
            else
            {
                AddFile(filePath);
                _currentIndex = _files.Count - 1;
            }
        }

        public string? GetNext()
        {
            if (HasNext)
            {
                _currentIndex++;
                return CurrentFile;
            }
            return null;
        }

        public string? GetPrevious()
        {
            if (HasPrevious)
            {
                _currentIndex--;
                return CurrentFile;
            }
            return null;
        }

        public string? GetCurrent()
        {
            return CurrentFile;
        }

        public void Clear()
        {
            _files.Clear();
            _currentIndex = -1;
        }
    }
}

