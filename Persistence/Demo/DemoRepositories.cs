using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Persistence.Demo
{
    public class DemoBookRepository : IBookRepository
    {
        private readonly DemoStore _s;
        public DemoBookRepository(DemoStore store) => _s = store;

        public Task<BookMetadata> Create(BookMetadata book)
        {
            lock (_s.Sync)
            {
                if (string.IsNullOrEmpty(book.Id)) book.Id = DemoStore.NewId();
                book.CreatedAt ??= DateTime.UtcNow;
                _s.Books.Add(Clone.Of(book));
                return Task.FromResult(Clone.Of(book));
            }
        }

        public Task<BookMetadata?> GetById(string id)
        {
            lock (_s.Sync)
                return Task.FromResult(Copy(_s.Books.FirstOrDefault(b => b.Id == id)));
        }

        public Task<BookMetadata?> GetByExternalId(string externalId)
        {
            lock (_s.Sync)
                return Task.FromResult(Copy(_s.Books.FirstOrDefault(b => b.BookWorkKey == externalId)));
        }

        public Task<List<BookMetadata>> GetByIds(List<string> ids)
        {
            lock (_s.Sync)
                return Task.FromResult(_s.Books.Where(b => ids.Contains(b.Id)).Select(Clone.Of).ToList());
        }

        public Task Delete(string id)
        {
            lock (_s.Sync) _s.Books.RemoveAll(b => b.Id == id);
            return Task.CompletedTask;
        }

        private static BookMetadata? Copy(BookMetadata? b) => b == null ? null : Clone.Of(b);
    }

    public class DemoInteractionRepository : IInteractionRepository
    {
        private readonly DemoStore _s;
        public DemoInteractionRepository(DemoStore store) => _s = store;

        public Task<Interaction?> GetById(string id)
        {
            lock (_s.Sync)
                return Task.FromResult(Copy(_s.Interactions.FirstOrDefault(i => i.Id == id)));
        }

        public Task<List<Interaction?>> GetByBookId(string bookId)
        {
            lock (_s.Sync)
                return Task.FromResult(_s.Interactions.Where(i => i.BookId == bookId)
                    .Select(i => (Interaction?)Clone.Of(i)).ToList());
        }

        public Task<Interaction?> GetByUserAndBook(string userId, string bookId)
        {
            lock (_s.Sync)
                return Task.FromResult(Copy(_s.Interactions.FirstOrDefault(i => i.UserId == userId && i.BookId == bookId)));
        }

        public Task Create(Interaction interaction)
        {
            lock (_s.Sync)
            {
                if (string.IsNullOrEmpty(interaction.Id)) interaction.Id = DemoStore.NewId();
                interaction.CreatedAt ??= DateTime.UtcNow;
                _s.Interactions.Add(Clone.Of(interaction));
            }
            return Task.CompletedTask;
        }

        public Task Update(Interaction interaction)
        {
            lock (_s.Sync)
            {
                var idx = _s.Interactions.FindIndex(i => i.Id == interaction.Id);
                if (idx >= 0)
                {
                    var copy = Clone.Of(interaction);
                    copy.CreatedAt ??= _s.Interactions[idx].CreatedAt;
                    _s.Interactions[idx] = copy;
                }
            }
            return Task.CompletedTask;
        }

        public Task<List<Interaction>> GetByUser(string userId)
        {
            lock (_s.Sync)
                return Task.FromResult(_s.Interactions.Where(i => i.UserId == userId).Select(Clone.Of).ToList());
        }

        public Task Delete(string id)
        {
            lock (_s.Sync) _s.Interactions.RemoveAll(i => i.Id == id);
            return Task.CompletedTask;
        }

        public Task<List<Interaction>> GetCompletedBooksByUserId(string userId)
        {
            lock (_s.Sync)
                return Task.FromResult(_s.Interactions
                    .Where(i => i.UserId == userId && i.Status == InteractionStatus.completed)
                    .Select(Clone.Of).ToList());
        }

        public Task<List<Interaction>> GetAllCompletedInPeriod(DateTime startOfMonth, DateTime endOfMonth)
        {
            lock (_s.Sync)
                return Task.FromResult(_s.Interactions
                    .Where(i => i.Status == InteractionStatus.completed
                                && i.FinishedAt >= startOfMonth && i.FinishedAt <= endOfMonth)
                    .Select(Clone.Of).ToList());
        }

        private static Interaction? Copy(Interaction? i) => i == null ? null : Clone.Of(i);
    }

    public class DemoUserRepository : IUserRepository
    {
        private readonly DemoStore _s;
        public DemoUserRepository(DemoStore store) => _s = store;

        public Task<List<Profile?>> SearchUsers(string query)
        {
            lock (_s.Sync)
                return Task.FromResult(_s.Profiles
                    .Where(p => p.Username.Contains(query ?? "", StringComparison.OrdinalIgnoreCase))
                    .Select(p => (Profile?)Clone.Of(p)).ToList());
        }

        public Task<Profile?> GetProfileByUsername(string username)
        {
            lock (_s.Sync)
                return Task.FromResult(Copy(_s.Profiles.FirstOrDefault(p => p.Username == username)));
        }

        public Task<Profile?> GetProfileById(string id)
        {
            lock (_s.Sync)
                return Task.FromResult(Copy(_s.Profiles.FirstOrDefault(p => p.Id == id)));
        }

        public Task<Profile> GetProfileForEdit(string userId)
        {
            lock (_s.Sync)
                return Task.FromResult(Copy(_s.Profiles.FirstOrDefault(p => p.Id == userId))!);
        }

        public Task<bool> UsernameExists(string username, string userId)
        {
            lock (_s.Sync)
                return Task.FromResult(_s.Profiles.Any(p => p.Username == username && p.Id != userId));
        }

        public Task<bool> UpdateProfile(Profile profile)
        {
            lock (_s.Sync)
            {
                var idx = _s.Profiles.FindIndex(p => p.Id == profile.Id);
                if (idx < 0) return Task.FromResult(false);
                var copy = Clone.Of(profile);
                copy.CreatedAt ??= _s.Profiles[idx].CreatedAt;
                _s.Profiles[idx] = copy;
                return Task.FromResult(true);
            }
        }

        private static Profile? Copy(Profile? p) => p == null ? null : Clone.Of(p);
    }

    public class DemoFollowRepository : IFollowRepository
    {
        private readonly DemoStore _s;
        public DemoFollowRepository(DemoStore store) => _s = store;

        public Task<Follow?> GetFollow(string followerId, string followingId)
        {
            lock (_s.Sync)
            {
                var f = _s.Follows.FirstOrDefault(x => x.FollowerId == followerId && x.FollowingId == followingId);
                return Task.FromResult(f == null ? null : Clone.Of(f));
            }
        }

        public Task<bool> AddFollow(Follow follow)
        {
            lock (_s.Sync)
            {
                if (!_s.Follows.Any(x => x.FollowerId == follow.FollowerId && x.FollowingId == follow.FollowingId))
                {
                    var copy = Clone.Of(follow);
                    if (copy.CreatedAt == default) copy.CreatedAt = DateTime.UtcNow;
                    _s.Follows.Add(copy);
                }
                return Task.FromResult(true);
            }
        }

        public Task<bool> RemoveFollow(Follow follow)
        {
            lock (_s.Sync)
                _s.Follows.RemoveAll(x => x.FollowerId == follow.FollowerId && x.FollowingId == follow.FollowingId);
            return Task.FromResult(true);
        }

        public Task<int> GetFollows(string userId)
        {
            lock (_s.Sync) return Task.FromResult(_s.Follows.Count(x => x.FollowerId == userId));
        }

        public Task<int> GetFollowers(string userId)
        {
            lock (_s.Sync) return Task.FromResult(_s.Follows.Count(x => x.FollowingId == userId));
        }

        public Task<List<string>> GetAcceptedFriendsIds(string currentUserId)
        {
            lock (_s.Sync)
                return Task.FromResult(_s.Follows.Where(x => x.FollowerId == currentUserId)
                    .Select(x => x.FollowingId).ToList());
        }
    }

    public class DemoBookListRepository : IBookListRepository
    {
        private readonly DemoStore _s;
        public DemoBookListRepository(DemoStore store) => _s = store;

        public Task<List<BookList>> GetByProfileId(string profileId)
        {
            lock (_s.Sync)
                return Task.FromResult(_s.Lists.Where(l => l.ProfileId == profileId).Select(Clone.Of).ToList());
        }

        public Task<BookList?> GetById(string id)
        {
            lock (_s.Sync)
            {
                var l = _s.Lists.FirstOrDefault(x => x.Id == id);
                return Task.FromResult(l == null ? null : Clone.Of(l));
            }
        }

        public Task<int> CountByProfileId(string profileId)
        {
            lock (_s.Sync) return Task.FromResult(_s.Lists.Count(l => l.ProfileId == profileId));
        }

        public Task<BookList> Create(BookList list)
        {
            lock (_s.Sync)
            {
                if (string.IsNullOrEmpty(list.Id)) list.Id = DemoStore.NewId();
                list.CreatedAt ??= DateTime.UtcNow;
                _s.Lists.Add(Clone.Of(list));
                return Task.FromResult(Clone.Of(list));
            }
        }

        public Task<BookList> Update(BookList list)
        {
            lock (_s.Sync)
            {
                var idx = _s.Lists.FindIndex(l => l.Id == list.Id);
                var copy = Clone.Of(list);
                if (idx >= 0)
                {
                    copy.CreatedAt ??= _s.Lists[idx].CreatedAt;
                    _s.Lists[idx] = copy;
                }
                return Task.FromResult(Clone.Of(copy));
            }
        }

        public Task Delete(string id)
        {
            lock (_s.Sync) _s.Lists.RemoveAll(l => l.Id == id);
            return Task.CompletedTask;
        }
    }

    public class DemoAchievementRepository : IAchievementRepository
    {
        private readonly DemoStore _s;
        public DemoAchievementRepository(DemoStore store) => _s = store;

        public Task<List<Achievement>> GetAll()
        {
            lock (_s.Sync) return Task.FromResult(_s.Achievements.Select(Clone.Of).ToList());
        }

        public Task<Achievement?> GetByName(string name)
        {
            lock (_s.Sync)
            {
                var a = _s.Achievements.FirstOrDefault(x => x.AchievementName == name);
                return Task.FromResult(a == null ? null : Clone.Of(a));
            }
        }

        public Task<List<UserAchievement>> GetUserAchievements(string profileId)
        {
            lock (_s.Sync)
                return Task.FromResult(_s.UserAchievements.Where(x => x.ProfileId == profileId).Select(Clone.Of).ToList());
        }

        public Task<UserAchievement?> GetUserAchievement(string profileId, string achievementId)
        {
            lock (_s.Sync)
            {
                var u = _s.UserAchievements.FirstOrDefault(x => x.ProfileId == profileId && x.AchievementId == achievementId);
                return Task.FromResult(u == null ? null : Clone.Of(u));
            }
        }

        public Task GrantAchievement(UserAchievement userAchievement)
        {
            lock (_s.Sync)
            {
                if (!_s.UserAchievements.Any(x => x.ProfileId == userAchievement.ProfileId
                                                  && x.AchievementId == userAchievement.AchievementId))
                    _s.UserAchievements.Add(Clone.Of(userAchievement));
            }
            return Task.CompletedTask;
        }

        public Task<int> CountCompletedByUser(string userId)
        {
            lock (_s.Sync)
                return Task.FromResult(_s.Interactions.Count(i => i.UserId == userId && i.Status == InteractionStatus.completed));
        }
    }
}
