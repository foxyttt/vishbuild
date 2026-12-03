using FileStoringService.Models;

namespace FileStoringService.UseCases.GetArtifact;

public static class GetArtifactMapper
{
    public static GetArtifactResponse ToResponse(Artifact artifact)
    {
        return new GetArtifactResponse(
            artifact.Id,
            artifact.FileName,
            artifact.Size,
            artifact.CreatedAt
        );
    }
}
