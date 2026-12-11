namespace KooliProjekt.Application.Data.Repositories
{
    public class CarModelRepository : BaseRepository<CarModel>, ICarModelRepository
    {
        public CarModelRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
