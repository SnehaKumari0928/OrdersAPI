namespace OrdersAPI.Services
{
    public class InventoryReservationService
    {

        private readonly object _sync = new();
        private int _stockOnHand;

        public InventoryReservationService(int initialStock)
        {
            _stockOnHand = initialStock;
        }

        public int StockOnHand
        {
            get
            {
                lock (_sync) { return _stockOnHand; }
            }
        }

        public Task<bool> TryReserveAsync(int quantity)
        {
            return Task.Run(() =>
            {
                lock (_sync)
                {
                    if (_stockOnHand < quantity)
                    {
                        return false;
                    }

                    _stockOnHand -= quantity;
                    return true;
                }
            });
        }
    }
}
