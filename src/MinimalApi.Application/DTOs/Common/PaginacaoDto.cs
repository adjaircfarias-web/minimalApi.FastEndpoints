namespace MinimalApi.Application.DTOs.Common;

public record PaginacaoRequest(
    int Pagina = 1,
    int TamanhoPagina = 10
);

public record PaginacaoResponse<T>(
    IEnumerable<T> Dados,
    int PaginaAtual,
    int TamanhoPagina,
    int TotalRegistros,
    int TotalPaginas
);
