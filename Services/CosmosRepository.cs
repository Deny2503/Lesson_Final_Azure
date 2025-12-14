using Lesson_Final_Azure.Models;
using Microsoft.Azure.Cosmos;

namespace Lesson_Final_Azure.Services
{
    public class CosmosRepository
    {
        private readonly CosmosClient _client;
        private readonly Container _images;
        private readonly Container _collections;
        private readonly Container _profiles;
        private readonly Container _comments;
        private readonly Container _likes;
        private readonly Container _subscriptions;
        private readonly Container _reports;
        private readonly Container _tagIndex;


        public CosmosRepository()
        {
            

            if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(key))
                throw new InvalidOperationException("COSMOS_ENDPOINT или COSMOS_KEY не заданы.");

            _client = new CosmosClient(endpoint, key);

            var db = _client.GetDatabase(dbId);

            _images = db.GetContainer("Images");
            _collections = db.GetContainer("Collections");
            _profiles = db.GetContainer("UserProfiles");
            _tagIndex = db.GetContainer("TagIndex");

            _comments = db.GetContainer("Comments");
            _likes = db.GetContainer("Likes");
            _subscriptions = db.GetContainer("Subscriptions");
            _reports = db.GetContainer("Reports");

            try
            {
                /*_images.ReadContainerAsync().GetAwaiter().GetResult();
                _collections.ReadContainerAsync().GetAwaiter().GetResult();
                _profiles.ReadContainerAsync().GetAwaiter().GetResult();
                _tagIndex.ReadContainerAsync().GetAwaiter().GetResult();

                _comments.ReadContainerAsync().GetAwaiter().GetResult();
                _likes.ReadContainerAsync().GetAwaiter().GetResult();
                _subscriptions.ReadContainerAsync().GetAwaiter().GetResult();
                _reports.ReadContainerAsync().GetAwaiter().GetResult();*/

                Console.WriteLine("✅ Cosmos: containers OK");
            }
            catch (CosmosException ex)
            {
                Console.WriteLine($"❌ Cosmos контейнер не найден или нет доступа: {ex.StatusCode}");
                Console.WriteLine(ex.Message);
                throw;
            }
        }


        public Task CreateImageAsync(ImageDoc img) =>
            _images.CreateItemAsync(img, new PartitionKey(img.ownerId));

        public async Task<ImageDoc?> GetImageByIdAsync(string imageId)
        {
            var q = new QueryDefinition("SELECT * FROM c WHERE c.imageId = @id")
                .WithParameter("@id", imageId);

            var it = _images.GetItemQueryIterator<ImageDoc>(q);
            while (it.HasMoreResults)
            {
                var page = await it.ReadNextAsync();
                var first = page.FirstOrDefault();
                if (first != null) return first;
            }
            return null;
        }

        public async Task<List<ImageDoc>> GetRecentPublicImagesAsync(int take = 200)
        {
            var q = new QueryDefinition("SELECT * FROM c WHERE c.isPublic = true");
            var it = _images.GetItemQueryIterator<ImageDoc>(q);

            var all = new List<ImageDoc>();
            while (it.HasMoreResults && all.Count < take)
            {
                var page = await it.ReadNextAsync();
                all.AddRange(page);
            }

            return all
                .OrderByDescending(i => i.createdAtUtc)
                .Take(take)
                .ToList();
        }

        public async Task<List<ImageDoc>> SearchPublicByTagsAsync(string[] tokens, int take = 30)
        {
            var q = new QueryDefinition("SELECT * FROM c WHERE c.isPublic = true");
            var it = _images.GetItemQueryIterator<ImageDoc>(q);

            var all = new List<ImageDoc>();
            while (it.HasMoreResults && all.Count < 400)
            {
                var page = await it.ReadNextAsync();
                all.AddRange(page);
            }

            int Score(ImageDoc img)
            {
                var tags = img.tags.Select(t => t.ToLowerInvariant()).ToHashSet();
                int s = 0;
                foreach (var t in tokens) if (tags.Contains(t)) s += 1;
                return s;
            }

            return all
                .Select(i => (img: i, score: Score(i)))
                .Where(x => x.score > 0)
                .OrderByDescending(x => x.score)
                .ThenByDescending(x => x.img.likesCount)
                .Take(take)
                .Select(x => x.img)
                .ToList();
        }


        public async Task<UserProfileDoc> GetOrCreateProfileAsync(string userId, string? displayName = null)
        {
            try
            {
                var resp = await _profiles.ReadItemAsync<UserProfileDoc>(userId, new PartitionKey(userId));
                return resp.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                var profile = new UserProfileDoc
                {
                    id = userId,
                    userId = userId,
                    displayName = displayName ?? userId
                };
                await _profiles.CreateItemAsync(profile, new PartitionKey(userId));
                return profile;
            }
        }

        public Task UpsertProfileAsync(UserProfileDoc profile)
        {
            profile.updatedAtUtc = DateTime.UtcNow;
            return _profiles.UpsertItemAsync(profile, new PartitionKey(profile.userId));
        }

        public async Task AppendSearchAsync(string userId, string query, int maxHistory = 15)
        {
            var profile = await GetOrCreateProfileAsync(userId);

            var q = query.Trim();
            if (q.Length == 0) return;

            profile.searchHistory.RemoveAll(x => x.Equals(q, StringComparison.OrdinalIgnoreCase));
            profile.searchHistory.Insert(0, q);

            if (profile.searchHistory.Count > maxHistory)
                profile.searchHistory = profile.searchHistory.Take(maxHistory).ToList();

            await UpsertProfileAsync(profile);
        }

        public async Task AddFavoriteTagsAsync(string userId, IEnumerable<string> tags, int maxFavorites = 50)
        {
            var profile = await GetOrCreateProfileAsync(userId);

            foreach (var t in tags.Select(x => x.Trim().ToLowerInvariant()).Where(x => x.Length > 0))
            {
                if (!profile.favoriteTags.Contains(t))
                    profile.favoriteTags.Add(t);
            }

            if (profile.favoriteTags.Count > maxFavorites)
                profile.favoriteTags = profile.favoriteTags.Take(maxFavorites).ToList();

            await UpsertProfileAsync(profile);
        }

        public async Task<List<CollectionDoc>> GetMyCollectionsAsync(string ownerId)
        {
            var q = new QueryDefinition("SELECT * FROM c WHERE c.ownerId = @o")
                .WithParameter("@o", ownerId);

            var it = _collections.GetItemQueryIterator<CollectionDoc>(q);
            var res = new List<CollectionDoc>();

            while (it.HasMoreResults)
            {
                var page = await it.ReadNextAsync();
                res.AddRange(page);
            }

            return res.OrderByDescending(c => c.createdAtUtc).ToList();
        }

        public async Task<CollectionDoc?> GetCollectionAsync(string ownerId, string collectionId)
        {
            var q = new QueryDefinition("SELECT * FROM c WHERE c.ownerId=@o AND c.collectionId=@id")
                .WithParameter("@o", ownerId)
                .WithParameter("@id", collectionId);

            var it = _collections.GetItemQueryIterator<CollectionDoc>(q);
            while (it.HasMoreResults)
            {
                var page = await it.ReadNextAsync();
                return page.FirstOrDefault();
            }
            return null;
        }

        public Task UpsertCollectionAsync(CollectionDoc col) =>
            _collections.UpsertItemAsync(col, new PartitionKey(col.ownerId));

        public Task DeleteCollectionAsync(CollectionDoc col) =>
            _collections.DeleteItemAsync<CollectionDoc>(col.id, new PartitionKey(col.ownerId));

        public async Task AddImageToCollectionAsync(string ownerId, string collectionId, string imageId)
        {
            var col = await GetCollectionAsync(ownerId, collectionId);
            if (col == null) throw new InvalidOperationException("Collection not found");

            if (!col.imageIds.Contains(imageId))
                col.imageIds.Add(imageId);

            await UpsertCollectionAsync(col);
        }

        public async Task<List<CollectionDoc>> SearchPublicCollectionsAsync(string[] tokens, int take = 30)
        {
            var q = new QueryDefinition("SELECT * FROM c WHERE c.isPublic = true");
            var it = _collections.GetItemQueryIterator<CollectionDoc>(q);

            var all = new List<CollectionDoc>();
            while (it.HasMoreResults && all.Count < 400)
            {
                var page = await it.ReadNextAsync();
                all.AddRange(page);
            }

            int Score(CollectionDoc c)
            {
                var text = (c.name + " " + c.description).ToLowerInvariant();
                int s = 0;
                foreach (var t in tokens) if (text.Contains(t)) s += 1;
                return s;
            }

            return all
                .Select(c => (c, score: Score(c)))
                .Where(x => x.score > 0)
                .OrderByDescending(x => x.score)
                .ThenByDescending(x => x.c.createdAtUtc)
                .Take(take)
                .Select(x => x.c)
                .ToList();
        }

        public async Task<List<CommentDoc>> GetCommentsAsync(string imageId, int take = 50)
        {
            var q = new QueryDefinition("SELECT * FROM c WHERE c.imageId=@id")
                .WithParameter("@id", imageId);

            var it = _comments.GetItemQueryIterator<CommentDoc>(q);
            var res = new List<CommentDoc>();

            while (it.HasMoreResults && res.Count < take)
            {
                var page = await it.ReadNextAsync();
                res.AddRange(page);
            }

            return res.OrderByDescending(c => c.createdAtUtc).ToList();
        }

        public Task AddCommentAsync(CommentDoc comment) =>
            _comments.CreateItemAsync(comment, new PartitionKey(comment.imageId));

        public async Task<bool> IsLikedAsync(string imageId, string userId)
        {
            var likeId = $"like_{imageId}_{userId}";
            try
            {
                await _likes.ReadItemAsync<LikeDoc>(likeId, new PartitionKey(imageId));
                return true;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return false;
            }
        }

        public async Task<bool> TryAddLikeAsync(ImageDoc img, string userId)
        {
            var like = new LikeDoc
            {
                id = $"like_{img.imageId}_{userId}",
                imageId = img.imageId,
                userId = userId
            };

            try
            {
                await _likes.CreateItemAsync(like, new PartitionKey(img.imageId));

                img.likesCount += 1;
                await _images.ReplaceItemAsync(img, img.id, new PartitionKey(img.ownerId));

                return true;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                return false;
            }
        }

        public async Task<bool> IsSubscribedAsync(string collectionId, string userId)
        {
            var id = $"sub_{collectionId}_{userId}";
            try
            {
                await _subscriptions.ReadItemAsync<SubscriptionDoc>(id, new PartitionKey(collectionId));
                return true;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return false;
            }
        }

        public async Task<bool> TrySubscribeAsync(string collectionId, string userId)
        {
            var sub = new SubscriptionDoc
            {
                id = $"sub_{collectionId}_{userId}",
                collectionId = collectionId,
                userId = userId
            };

            try
            {
                await _subscriptions.CreateItemAsync(sub, new PartitionKey(collectionId));
                return true;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                return false;
            }
        }

        public async Task<List<SubscriptionDoc>> GetMySubscriptionsAsync(string userId, int take = 50)
        {
            var q = new QueryDefinition("SELECT * FROM c WHERE c.userId=@u")
                .WithParameter("@u", userId);

            var it = _subscriptions.GetItemQueryIterator<SubscriptionDoc>(q);
            var res = new List<SubscriptionDoc>();

            while (it.HasMoreResults && res.Count < take)
            {
                var page = await it.ReadNextAsync();
                res.AddRange(page);
            }

            return res.OrderByDescending(s => s.createdAtUtc).ToList();
        }

        public Task CreateReportAsync(ReportDoc report) =>
            _reports.CreateItemAsync(report, new PartitionKey(report.targetId));

        public async Task<List<ReportDoc>> GetOpenReportsAsync(int take = 100)
        {
            var q = new QueryDefinition("SELECT * FROM c WHERE c.status='open'");
            var it = _reports.GetItemQueryIterator<ReportDoc>(q);

            var res = new List<ReportDoc>();
            while (it.HasMoreResults && res.Count < take)
            {
                var page = await it.ReadNextAsync();
                res.AddRange(page);
            }

            return res.OrderByDescending(r => r.createdAtUtc).ToList();
        }

        public Task CloseReportAsync(ReportDoc report)
        {
            report.status = "closed";
            return _reports.ReplaceItemAsync(report, report.id, new PartitionKey(report.targetId));
        }

        public async Task<List<ImageDoc>> GetFlaggedImagesAsync(int take = 100)
        {
            var q = new QueryDefinition("SELECT * FROM c WHERE c.isPublic=true");
            var it = _images.GetItemQueryIterator<ImageDoc>(q);
            var all = new List<ImageDoc>();

            while (it.HasMoreResults && all.Count < take)
            {
                var page = await it.ReadNextAsync();
                all.AddRange(page);
            }

            return all
                .Where(i => (i.adultScore > 0.5 || i.racyScore > 0.5) || i.isBlocked)
                .OrderByDescending(i => i.adultScore + i.racyScore)
                .ToList();
        }

        public async Task BlockImageAsync(ImageDoc img, string reason)
        {
            img.isBlocked = true;
            img.isPublic = false;
            img.blockedReason = reason ?? "";
            await _images.ReplaceItemAsync(img, img.id, new PartitionKey(img.ownerId));
        }

        public async Task UnblockImageAsync(ImageDoc img)
        {
            img.isBlocked = false;
            img.blockedReason = "";
            await _images.ReplaceItemAsync(img, img.id, new PartitionKey(img.ownerId));
        }

        public async Task SetUserBannedAsync(string userId, bool banned)
        {
            var profile = await GetOrCreateProfileAsync(userId);
            profile.isBanned = banned;
            await UpsertProfileAsync(profile);
        }
        public async Task UpsertTagIndexForImageAsync(string imageId, IEnumerable<string> tags)
        {
            foreach (var t in tags.Select(x => x.Trim().ToLowerInvariant()).Where(x => x.Length > 0).Distinct())
            {
                var item = new TagIndexItem
                {
                    id = $"{t}_{imageId}",
                    tag = t,
                    imageId = imageId
                };

                await _tagIndex.UpsertItemAsync(item, new PartitionKey(t));
            }
        }

        public async Task<List<string>> GetImageIdsByTagAsync(string tag, int take = 200)
        {
            tag = tag.Trim().ToLowerInvariant();
            if (tag.Length == 0) return new List<string>();

            var q = new QueryDefinition("SELECT TOP @take c.imageId FROM c WHERE c.tag = @tag")
                .WithParameter("@take", take)
                .WithParameter("@tag", tag);

            var it = _tagIndex.GetItemQueryIterator<dynamic>(
                q,
                requestOptions: new QueryRequestOptions { PartitionKey = new PartitionKey(tag) }
            );

            var res = new List<string>();
            while (it.HasMoreResults && res.Count < take)
            {
                var page = await it.ReadNextAsync();
                foreach (var row in page)
                {
                    string? id = row?.imageId;
                    if (!string.IsNullOrWhiteSpace(id))
                        res.Add(id);
                }
            }

            return res;
        }

        public async Task<List<ImageDoc>> GetImagesByImageIdsAsync(IEnumerable<string> imageIds, int take = 60)
        {
            var ids = imageIds.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().Take(200).ToList();
            if (ids.Count == 0) return new List<ImageDoc>();


            var inList = string.Join(", ", ids.Select((_, i) => $"@id{i}"));
            var q = new QueryDefinition($"SELECT * FROM c WHERE c.imageId IN ({inList}) AND c.isPublic = true AND (IS_DEFINED(c.isBlocked)=false OR c.isBlocked=false)");

            for (int i = 0; i < ids.Count; i++)
                q.WithParameter($"@id{i}", ids[i]);

            var it = _images.GetItemQueryIterator<ImageDoc>(q);

            var res = new List<ImageDoc>();
            while (it.HasMoreResults && res.Count < take)
            {
                var page = await it.ReadNextAsync();
                res.AddRange(page);
            }

            return res.Take(take).ToList();
        }
    }
}