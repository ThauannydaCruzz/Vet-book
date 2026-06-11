import 'api_service.dart';
import '../models/pet_model.dart';
import '../models/api_response.dart';
import '../utils/constants.dart';

class PetService {
  static Future<PagedResult<PetModel>> listar({
    String? nome,
    String? donoId,
    int page = 1,
    int pageSize = 20,
  }) async {
    var url = '${ApiConstants.pets}?page=$page&pageSize=$pageSize';
    if (nome   != null && nome.isNotEmpty) url += '&nome=$nome';
    if (donoId != null) url += '&donoId=$donoId';
    final res = await ApiService.get(url);
    return PagedResult.fromJson(
      res['data'] as Map<String, dynamic>,
      PetModel.fromJson,
    );
  }

  static Future<List<PetModel>> listarPorDono(String donoId) async {
    final res  = await ApiService.get(ApiConstants.petsByDono(donoId));
    final data = res['data'] as List<dynamic>;
    return data.map((e) => PetModel.fromJson(e as Map<String, dynamic>)).toList();
  }

  static Future<PetModel> obterPorId(String id) async {
    final res = await ApiService.get(ApiConstants.petById(id));
    return PetModel.fromJson(res['data'] as Map<String, dynamic>);
  }

  static Future<PetModel> criar(CreatePetRequest request) async {
    final res = await ApiService.post(ApiConstants.pets, request.toJson());
    return PetModel.fromJson(res['data'] as Map<String, dynamic>);
  }

  static Future<void> remover(String id) async {
    await ApiService.delete(ApiConstants.petById(id));
  }
}
