namespace NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;

public interface IImageStorageService
{
    BlobResult PrepareBlob(Stream content, string imageName);
}