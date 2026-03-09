namespace HackerNewsApi.Infrastructure
{
    public class ThrottlingDelegationHandler : DelegatingHandler
    {
        private readonly SemaphoreSlim _sem;

        public ThrottlingDelegationHandler(SemaphoreSlim sem)
        {
            _sem = sem;
        }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await _sem.WaitAsync(cancellationToken);
            try
            {
                return await base.SendAsync(request, cancellationToken);
            }
            finally
            {
                _sem.Release();
            }
        }
    }
}
