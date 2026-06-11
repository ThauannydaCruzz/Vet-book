
class DonoModel {
  final String id;           // GUID gerado pelo backend
  final String nome;
  final String cpf;          // CPF formatado (ex: "123.456.789-09")
  final String email;
  final String telefone;
  final String endereco;
  final String dataCadastro; // Data de criação da conta (ISO 8601)

  DonoModel({
    required this.id,
    required this.nome,
    required this.cpf,
    required this.email,
    required this.telefone,
    required this.endereco,
    required this.dataCadastro,
  });

  factory DonoModel.fromJson(Map<String, dynamic> json) => DonoModel(
        id:           json['id']           as String,
        nome:         json['nome']         as String,
        cpf:          json['cpf']          as String,
        email:        json['email']        as String,
        telefone:     json['telefone']     as String,
        endereco:     json['endereco']     as String,
        dataCadastro: json['dataCadastro'] as String,
      );
}

class CreateDonoRequest {
  final String nome;
  final String cpf;      // Sem formatação (apenas dígitos) ou com pontuação — backend valida
  final String email;
  final String telefone;
  final String endereco;
  final String senha;    // Senha em texto puro — será hasheada no backend

  CreateDonoRequest({
    required this.nome,
    required this.cpf,
    required this.email,
    required this.telefone,
    required this.endereco,
    required this.senha,
  });

  Map<String, dynamic> toJson() => {
        'nome':     nome,
        'cpf':      cpf,
        'email':    email,
        'telefone': telefone,
        'endereco': endereco,
        'senha':    senha,
      };
}
