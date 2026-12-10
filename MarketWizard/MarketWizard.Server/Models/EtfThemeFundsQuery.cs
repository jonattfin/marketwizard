using System.Globalization;
using MarketWizard.Contracts.Models;
using MarketWizard.Modules.Catalog.Application.Queries;
using MediatR;

namespace MarketWizard.Server.Models;

[ExtendObjectType(typeof(Query))]
public class EtfThemeFundsQuery
{
    [UsePaging(IncludeTotalCount = true)]
    public async Task<IEnumerable<EtfByIdItemDto>> GetEtfThemeFunds(
        string id, string? search, ISender sender, CancellationToken cancellationToken)
    {
        var theme = await sender.Send(new GetEtfByIdQuery(id), cancellationToken);
        var term = search?.Trim();
        var funds = theme?.Items ?? [];
        return funds.OrderBy(fund => fund.Isin).Where(fund =>
            string.IsNullOrEmpty(term) ||
            fund.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            fund.Isin.ToString(CultureInfo.InvariantCulture).Contains(term, StringComparison.OrdinalIgnoreCase) ||
            fund.FundDomicile.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            fund.UseOfProfits.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            fund.ReplicationMethod.Contains(term, StringComparison.OrdinalIgnoreCase));
    }
}