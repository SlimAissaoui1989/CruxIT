using CruxIT.Library.API.Controller;
using CruxIT.Library.DataToolkit.RepositoryPattern;

namespace CruxIT.Library.API.Tests.Fixtures;

internal sealed class TestController : CxControllerBase
{
    public TestController(UnitOfWork unitOfWork)
        : base(unitOfWork) { }
}
