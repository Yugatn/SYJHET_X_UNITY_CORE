namespace AmbivalentSolipsism.Core.Save
{
    public interface ISaveService
    {
        void Save(SaveData data, string slot);
        SaveData Load(string slot);
        bool HasSave(string slot);
        void Delete(string slot);
    }
}
