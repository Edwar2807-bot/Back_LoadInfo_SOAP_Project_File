using MongoDB.Driver;

namespace Back_LoadInfo_WCF_Project_File.Data.Mongo
{

    public class ProcessedFileMetadataRepository
    {
        private readonly IMongoCollection<ProcessedFileMetadataDocument> _collection;

        public ProcessedFileMetadataRepository(IMongoDatabase db)
        {
            _collection = db.GetCollection<ProcessedFileMetadataDocument>(
                "processed_file_metadata"
            );
        }

        public ProcessedFileMetadataDocument? GetByFileTableId(long fileTableId)
            => _collection.Find(x => x.FileTableId == fileTableId).FirstOrDefault();
    }

}
