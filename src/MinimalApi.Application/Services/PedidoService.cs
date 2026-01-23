using MinimalApi.Application.DTOs.Common;
using MinimalApi.Application.DTOs.Pedidos;
using MinimalApi.Application.Interfaces;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Exceptions;
using MinimalApi.Domain.Interfaces.Repositories;

namespace MinimalApi.Application.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IProdutoRepository _produtoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        IProdutoRepository produtoRepository,
        IUnitOfWork unitOfWork)
    {
        _pedidoRepository = pedidoRepository;
        _produtoRepository = produtoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PedidoResponse> CriarAsync(PedidoRequest request, CancellationToken cancellationToken = default)
    {
        var produto = await _produtoRepository.ObterPorIdAsync(request.ProdutoId, cancellationToken)
            ?? throw new EntidadeNaoEncontradaException("Produto", request.ProdutoId);

        if (!produto.Quantidade.TemEstoqueSuficiente(request.QuantidadeProduto))
            throw new EstoqueInsuficienteException(
                produto.NomeProduto,
                produto.Quantidade.Valor,
                request.QuantidadeProduto);

        var pedido = Pedido.Criar(request.DataPedido, request.NomeCliente);
        pedido.AdicionarItem(produto, request.QuantidadeProduto);

        produto.ReduzirEstoque(request.QuantidadeProduto);

        await _pedidoRepository.AdicionarAsync(pedido, cancellationToken);
        _produtoRepository.Atualizar(produto);
        await _unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(pedido);
    }

    public async Task<PedidoResponse?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.ObterComItensAsync(id, cancellationToken);
        return pedido is null ? null : MapToResponse(pedido);
    }

    public async Task<PaginacaoResponse<PedidoListagemResponse>> ListarPaginadoAsync(
        PaginacaoRequest request,
        CancellationToken cancellationToken = default)
    {
        var (pedidos, totalRegistros) = await _pedidoRepository.ObterPaginadoAsync(
            request.Pagina,
            request.TamanhoPagina,
            cancellationToken);

        var dados = pedidos.Select(p => new PedidoListagemResponse(
            p.Id,
            p.DataPedido,
            p.NomeCliente,
            p.Itens.Select(i => new ProdutoPedidoResponse(
                i.Produto.NomeProduto,
                i.Quantidade,
                i.PrecoUnitario.Valor
            )).ToList(),
            p.Itens.Sum(i => i.Quantidade),
            p.ValorTotal.Valor
        ));

        var totalPaginas = (int)Math.Ceiling((double)totalRegistros / request.TamanhoPagina);

        return new PaginacaoResponse<PedidoListagemResponse>(
            dados,
            request.Pagina,
            request.TamanhoPagina,
            totalRegistros,
            totalPaginas
        );
    }

    public async Task<PedidoResponse> AtualizarAsync(Guid id, AtualizarPedidoRequest request, CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.ObterComItensAsync(id, cancellationToken)
            ?? throw new EntidadeNaoEncontradaException("Pedido", id);

        pedido.Atualizar(request.DataPedido, request.NomeCliente);

        _pedidoRepository.Atualizar(pedido);
        await _unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(pedido);
    }

    public async Task<bool> DeletarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.ObterComItensAsync(id, cancellationToken);
        if (pedido is null) return false;

        foreach (var item in pedido.Itens)
        {
            var produto = await _produtoRepository.ObterPorIdAsync(item.ProdutoId, cancellationToken);
            produto?.AumentarEstoque(item.Quantidade);
        }

        _pedidoRepository.Remover(pedido);
        await _unitOfWork.CommitAsync(cancellationToken);
        return true;
    }

    private static PedidoResponse MapToResponse(Pedido pedido) => new(
        pedido.Id,
        pedido.DataPedido,
        pedido.NomeCliente,
        pedido.Itens.Select(i => new ItemPedidoResponse(
            i.ProdutoId,
            i.Produto.NomeProduto,
            i.Quantidade,
            i.PrecoUnitario.Valor,
            i.ValorTotal.Valor
        )).ToList(),
        pedido.ValorTotal.Valor,
        pedido.CriadoEm
    );
}
