import 'admin_auth_service.dart';
import 'api_service.dart';
import '../models/veterinario_model.dart';
import '../models/api_response.dart';
import '../utils/constants.dart';

class VeterinarioService {
  static Future<List<VeterinarioModel>> listarAtivos() async {
    final res  = await ApiService.get(ApiConstants.veterinariosAtivos);
    final data = res['data'] as List<dynamic>? ?? [];
    return data.map((e) => VeterinarioModel.fromJson(e as Map<String, dynamic>)).toList();
  }

  static Future<PagedResult<VeterinarioModel>> listar({
    String? nome,
    int page = 1,
    int pageSize = 50,
    String? customToken,
  }) async {
    var url = '${ApiConstants.veterinarios}?page=$page&pageSize=$pageSize';
    if (nome != null && nome.isNotEmpty) url += '&nome=$nome';
    final token = customToken ?? await AdminAuthService.getAdminToken();
    final res = await ApiService.get(url, customToken: token);
    return PagedResult.fromJson(
      res['data'] as Map<String, dynamic>,
      VeterinarioModel.fromJson,
    );
  }

  static Future<VeterinarioModel> criar(CreateVeterinarioRequest request) async {
    final adminToken = await AdminAuthService.getAdminToken();
    final res = await ApiService.post(
      ApiConstants.veterinarios,
      request.toJson(),
      customToken: adminToken,
    );
    return VeterinarioModel.fromJson(res['data'] as Map<String, dynamic>);
  }

  static Future<void> ativar(String id) async {
    final adminToken = await AdminAuthService.getAdminToken();
    await ApiService.patch(ApiConstants.veterinarioAtivar(id), customToken: adminToken);
  }

  static Future<void> inativar(String id) async {
    final adminToken = await AdminAuthService.getAdminToken();
    await ApiService.patch(ApiConstants.veterinarioInativar(id), customToken: adminToken);
  }

  static Future<void> remover(String id) async {
    final adminToken = await AdminAuthService.getAdminToken();
    await ApiService.delete(ApiConstants.veterinarioById(id), customToken: adminToken);
  }
}
