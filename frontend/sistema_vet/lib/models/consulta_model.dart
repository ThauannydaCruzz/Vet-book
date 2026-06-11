class ConsultaModel {
  final String  id;
  final String  petId;
  final String? nomePet;           // Pode ser nulo se a API não retornar o nome
  final String  veterinarioId;
  final String? nomeVeterinario;   // Pode ser nulo se a API não retornar o nome
  final DateTime dataConsulta;
  final String  motivoConsulta;
  final String  statusConsulta;    // "Agendada", "Confirmada", "Finalizada" ou "Cancelada"
  final String? observacoes;
  final DateTime dataCadastro;

  ConsultaModel({
    required this.id,
    required this.petId,
    this.nomePet,
    required this.veterinarioId,
    this.nomeVeterinario,
    required this.dataConsulta,
    required this.motivoConsulta,
    required this.statusConsulta,
    this.observacoes,
    required this.dataCadastro,
  });

  factory ConsultaModel.fromJson(Map<String, dynamic> json) => ConsultaModel(
        id:               json['id']               as String,
        petId:            json['petId']            as String,
        nomePet:          json['nomePet']          as String?,
        veterinarioId:    json['veterinarioId']    as String,
        nomeVeterinario:  json['nomeVeterinario']  as String?,
        dataConsulta:     DateTime.parse(json['dataConsulta'] as String),
        motivoConsulta:   json['motivoConsulta']   as String? ?? '',
        statusConsulta:   json['statusConsulta']   as String? ?? 'Agendada',
        observacoes:      json['observacoes']      as String?,
        dataCadastro:     DateTime.tryParse(
                            json['dataCadastro'] as String? ??
                            json['dataCriacao']  as String? ?? '') ??
                          DateTime.now(),
      );

  bool get isPendente  => statusConsulta == 'Agendada' || statusConsulta == 'Confirmada';

  bool get isCancelada => statusConsulta == 'Cancelada';

  bool get isFinalizada => statusConsulta == 'Finalizada';

  String get tituloPet => nomePet ?? 'Pet';

  String get tituloVet => nomeVeterinario ?? 'Veterinario';
}

class CreateConsultaRequest {
  final String   petId;
  final String   veterinarioId;
  final DateTime dataConsulta;
  final String   motivoConsulta;
  final String?  observacoes;

  CreateConsultaRequest({
    required this.petId,
    required this.veterinarioId,
    required this.dataConsulta,
    required this.motivoConsulta,
    this.observacoes,
  });

  Map<String, dynamic> toJson() => {
    'petId':          petId,
    'veterinarioId':  veterinarioId,
    'dataConsulta':   dataConsulta.toUtc().toIso8601String(), // API espera UTC
    'motivoConsulta': motivoConsulta,
    'observacoes':    observacoes,
  };
}
