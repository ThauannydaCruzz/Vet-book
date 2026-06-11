
class ApiResponse<T> {
  final bool success;       // true = operação bem-sucedida
  final String message;     // Mensagem descritiva (ex: "Consulta agendada com sucesso")
  final T? data;            // Dados retornados (pode ser null em operações como DELETE)
  final List<String>? errors; // Lista de erros de validação (ex: ["CPF inválido"])

  ApiResponse({
    required this.success,
    required this.message,
    this.data,
    this.errors,
  });

  factory ApiResponse.fromJson(
    Map<String, dynamic> json,
    T Function(dynamic)? fromData,
  ) {
    return ApiResponse<T>(
      success: json['success'] as bool? ?? false,
      message: json['message'] as String? ?? '',
      data: json['data'] != null && fromData != null
          ? fromData(json['data'])
          : null,
      errors: (json['errors'] as List<dynamic>?)
          ?.map((e) => e.toString())
          .toList(),
    );
  }
}

class PagedResult<T> {
  final List<T> items;        // Itens da página atual
  final int totalItems;       // Total de registros no banco (todas as páginas)
  final int page;             // Página atual (começa em 1)
  final int pageSize;         // Quantidade de itens por página
  final int totalPages;       // Total de páginas disponíveis
  final bool hasPreviousPage; // Há uma página anterior?
  final bool hasNextPage;     // Há uma próxima página?

  PagedResult({
    required this.items,
    required this.totalItems,
    required this.page,
    required this.pageSize,
    required this.totalPages,
    required this.hasPreviousPage,
    required this.hasNextPage,
  });

  factory PagedResult.fromJson(
    Map<String, dynamic> json,
    T Function(Map<String, dynamic>) fromItem,
  ) {
    return PagedResult<T>(
      items: (json['items'] as List<dynamic>? ?? [])
          .map((e) => fromItem(e as Map<String, dynamic>))
          .toList(),
      totalItems:      json['totalItems']      as int? ?? 0,
      page:            json['page']            as int? ?? 1,
      pageSize:        json['pageSize']        as int? ?? 10,
      totalPages:      json['totalPages']      as int? ?? 0,
      hasPreviousPage: json['hasPreviousPage'] as bool? ?? false,
      hasNextPage:     json['hasNextPage']     as bool? ?? false,
    );
  }
}
