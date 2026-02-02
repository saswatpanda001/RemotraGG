namespace Remotra.Core.Common;

public interface ISoftDelete
{
    bool IsDeleted { get; }
    DateTime? DeletedAt { get; }
    void SoftDelete();
    void Restore();
}
