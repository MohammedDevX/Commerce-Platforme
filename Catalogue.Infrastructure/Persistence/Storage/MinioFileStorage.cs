using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Options;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using Minio.Exceptions;

namespace Catalogue.Infrastructure.Persistence.Storage
{
    public class MinioFileStorage : IFileStorage, IReadable
    {
        private readonly IMinioClient _minio;
        private readonly string _bucketName = string.Empty;
        private readonly IOptions<MinioStorageOptions> _options;

        public MinioFileStorage(IMinioClient minio, IOptions<MinioStorageOptions> options)
        {
            _options = options;
            _bucketName = _options.Value.BucketName;
            _minio = minio;
        }


        public async Task SaveAsync(ImageUpload imageUpload, CancellationToken ct)
        {
            try
            {
                // Ensure that minio contains current bucket 

                var bucket = new BucketExistsArgs().WithBucket(_bucketName);
                if (!await _minio.BucketExistsAsync(bucket, ct))
                {
                    await _minio.MakeBucketAsync(new MakeBucketArgs().WithBucket(_bucketName), ct);
                }

                if (string.IsNullOrWhiteSpace(imageUpload.ContentType))
                    throw new ArgumentException("ContentType is not valid");

                if (string.IsNullOrWhiteSpace(imageUpload.FileName))
                    throw new ArgumentException("FileName is not valid");

                // Upload file in minio
                var fileObject = new PutObjectArgs()
                    .WithBucket(_bucketName)
                    .WithContentType(imageUpload.ContentType)
                    .WithObjectSize(imageUpload.FileSize)
                    .WithStreamData(imageUpload.Content)
                    .WithObject(imageUpload.FileKey);

                await _minio.PutObjectAsync(fileObject, ct);
            } catch (MinioException ex)
            {
                Console.WriteLine(ex.Message);
                // Log
                throw;
            }
        }

        public async Task Delete(string fileKey, CancellationToken ct)
        {
            try
            {
                var statArgs = new StatObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(fileKey);

                // Verify if bucket and object exists, of not ot throws exception
                await _minio.StatObjectAsync(statArgs, ct).ConfigureAwait(false);

                var removeObject = new RemoveObjectArgs()
                    .WithBucket(_bucketName)
                    .WithObject(fileKey);

                await _minio.RemoveObjectAsync(removeObject, ct);
            } catch (MinioException ex)
            {
                Console.WriteLine(ex.Message);
                // Log
                throw;
            }
        }

        public async Task<string> GetAccessUrlAsync(string fileKey, CancellationToken ct)
        {
            string presignedUrl = string.Empty;
            try
            {
                var statArgs = new StatObjectArgs()
                    .WithBucket(_bucketName)
                    .WithObject(fileKey);

                // Verify if bucket and object exists, of not ot throws exception
                await _minio.StatObjectAsync(statArgs, ct).ConfigureAwait(false);

                var args = new PresignedGetObjectArgs()
                    .WithBucket(_bucketName)
                    .WithObject(fileKey)
                    .WithExpiry(5000);

                presignedUrl = await _minio.PresignedGetObjectAsync(args);
            }
            catch (MinioException ex)
            {
                Console.WriteLine(ex.Message);
                // Add logs when integrate it
                throw;
            }

            return presignedUrl;
        }
    }
}