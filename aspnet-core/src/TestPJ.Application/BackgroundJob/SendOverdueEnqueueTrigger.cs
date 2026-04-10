using System.Threading.Tasks;
using Abp.BackgroundJobs;
using Abp.Dependency;

namespace TestPJ.BackgroundJob
{
    public class SendOverdueEnqueueTrigger : ITransientDependency
    {
        private readonly IBackgroundJobManager _backgroundJobManager;

        public SendOverdueEnqueueTrigger(IBackgroundJobManager backgroundJobManager)
        {
            _backgroundJobManager = backgroundJobManager;
        }

        public Task Enqueue()
        {
            return _backgroundJobManager.EnqueueAsync<AbpSendOverdueEmailsJob, AbpSendOverdueEmailsArgs>(new AbpSendOverdueEmailsArgs());
        }
    }
}
