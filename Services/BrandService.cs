//using Farmacity.Apis.Be.Catalog.Brand.V1;

//namespace pruebaCommon.Services
//{

//    public class BrandService
//    {
//        private readonly IBrandApiClient _brandApiClient;

//        public BrandService(IBrandApiClient brandApiClient)
//        {
//            _brandApiClient = brandApiClient;
//        }

//        public void ObtenerMarcas()
//        {
//            var marcas = _brandApiClient
//                .GetAllBrands()
//                .Where(b => b.Active)
//                .ToList();

//            foreach (var marca in marcas)
//            {
//                Console.WriteLine($"Marca: {marca.Name}");
//            }
//        }
//    }
//}