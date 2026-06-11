import 'api_service.dart';
import '../models/consulta_model.dart';
import '../models/api_response.dart';
import '../utils/constants.dart';

class ConsultaService {
  static Future<PagedResult<ConsultaModel>> listar({
    String? petId,
    String? veterinarioId,
    String? donoId,
    String? status,
    DateTime? dataInicio,
    DateTime? dataFim,
    int page = 1,
    int pageSize = 50,
  }) async {
    var url = '${ApiConstants.consultas}?page=$page&pageSize=$pageSize';
    if (petId         != null) url += '&petId=$petId';
    if (veterinarioId != null) url += '&veterinarioId=$veterinarioId';
    if (donoId        != null) url += '&donoId=$donoId';
    if (status        != null) url += '&status=$status';
    if (dataInicio    != null) url += '&dataInicio=${dataInicio.toUtc().toIso8601String()}';
    if (dataFim       != null) url += '&dataFim=${dataFim.toUtc().toIso8601String()}';
    final res = await ApiService.get(url);
    return PagedResult.fromJson(
      res['data'] as Map<String, dynamic>,
      ConsultaModel.fromJson,
    );
  }

  static Future<List<ConsultaModel>> listarPorPet(String petId) async {
    final res  = await ApiService.get(ApiConstants.consultasPorPet(petId));
    final data = res['data'] as List<dynamic>;
    return data.map((e) => ConsultaModel.fromJson(e as Map<String, dynamic>)).toList();
  }

  static Future<List<ConsultaModel>> listarPorVet(String vetId, {String? customToken}) async {
    final url  = '${ApiConstants.consultas}?veterinarioId=$vetId&pageSize=200';
    final res  = await ApiService.get(url, customToken: customToken);
    final data = res['data'] as Map<String, dynamic>? ?? {};
    final items = data['items'] as List<dynamic>? ?? [];
    return items.map((e) => ConsultaModel.fromJson(e as Map<String, dynamic>)).toList();
  }

  static Future<ConsultaModel> agendar(CreateConsultaRequest request) async {
    final res = await ApiService.post(ApiConstants.consultas, request.toJson());
    return ConsultaModel.fromJson(res['data'] as Map<String, dynamic>);
  }

  static Future<void> cancelar(String id, String motivo, {String? customToken}) async {
    await ApiService.patch(
      ApiConstants.consultaCancelar(id),
      body: {'motivoCancelamento': motivo},
      customToken: customToken,
    );
  }

  static Future<void> confirmar(String id, {String? customToken}) async {
    await ApiService.patch(ApiConstants.consultaConfirmar(id), customToken: customToken);
  }

  static Future<void> finalizar(String id, String observacoes, {String? customToken}) async {
    await ApiService.patch(
      ApiConstants.consultaFinalizar(id),
      body: {'observacoes': observacoes},
      customToken: customToken,
    );
  }
}
