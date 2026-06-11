import 'admin_auth_service.dart';
import 'api_service.dart';
import '../models/dono_model.dart';
import '../models/api_response.dart';
import '../utils/constants.dart';

class DonoService {
  static Future<PagedResult<DonoModel>> listar({
    String? nome,
    int page = 1,
    int pageSize = 50,
    String? customToken,
  }) async {
    var url = '${ApiConstants.donos}?page=$page&pageSize=$pageSize';
    if (nome != null && nome.isNotEmpty) url += '&nome=$nome';
    final token = customToken ?? await AdminAuthService.getAdminToken();
    final res = await ApiService.get(url, customToken: token);
    return PagedResult.fromJson(
      res['data'] as Map<String, dynamic>,
      DonoModel.fromJson,
    );
  }

  static Future<DonoModel> obterPorId(String id) async {
    final res = await ApiService.get(ApiConstants.donoById(id));
    return DonoModel.fromJson(res['data'] as Map<String, dynamic>);
  }

  static Future<DonoModel> criar(CreateDonoRequest request) async {
    final res = await ApiService.post(ApiConstants.donos, request.toJson(), auth: false);
    return DonoModel.fromJson(res['data'] as Map<String, dynamic>);
  }

  static Future<void> remover(String id) async {
    final adminToken = await AdminAuthService.getAdminToken();
    await ApiService.delete(ApiConstants.donoById(id), customToken: adminToken);
  }
}
