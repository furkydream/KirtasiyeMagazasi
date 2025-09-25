using KirtasiyeMagazasi.Enums;

namespace KirtasiyeMagazasi.Models
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public EntityStatus Status { get; set; } = EntityStatus.Active;

        public void SetActive()
        {
            if (Status == EntityStatus.Passive) { Status = EntityStatus.Active; }
        }
        public void SetPassive()
        {
            if (Status == EntityStatus.Active) { Status = EntityStatus.Passive; }
        }
    }
}
