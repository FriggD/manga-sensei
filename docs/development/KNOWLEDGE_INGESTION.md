# MangaSensei — Knowledge Ingestion

Este documento define como o MangaSensei ingere, processa e valida conhecimento externo para alimentar o sistema RAG.

**Princípio Fundamental:** Isso não é treinamento de modelo. É curadoria estruturada.

---

## Purpose

- Definir processo rigoroso de ingestão de conhecimento
- Garantir qualidade e confiabilidade das fontes
- Estabelecer pipeline de validação e processamento
- Manter consistência com conceitos do sistema
- Prevenir contaminação por conteúdo inadequado

---

## Accepted Sources

### ✅ Fontes Permitidas

**1. PDFs Técnicos (Livros e Artigos)**
```json
{
  "type": "TECHNICAL_PDF",
  "criteria": {
    "author_credentials": "verified technical authority",
    "publication_date": "< 5 years old OR timeless concepts",
    "publisher_reputation": "established technical publisher",
    "peer_review": "preferred but not mandatory for books"
  },
  "examples": [
    "Clean Code - Robert Martin",
    "Effective Java - Joshua Bloch", 
    "You Don't Know JS - Kyle Simpson"
  ]
}
```

**2. Documentações Oficiais**
```json
{
  "type": "OFFICIAL_DOCUMENTATION",
  "criteria": {
    "source_authority": "language/framework maintainers",
    "version_relevance": "current or LTS versions",
    "completeness": "comprehensive coverage of topics",
    "maintenance_status": "actively maintained"
  },
  "examples": [
    "Microsoft .NET Documentation",
    "Python Official Documentation",
    "MDN Web Docs"
  ]
}
```

**3. Artigos Técnicos Revisados**
```json
{
  "type": "REVIEWED_ARTICLES",
  "criteria": {
    "publication_venue": "reputable technical publications",
    "author_expertise": "demonstrated technical competence",
    "factual_content": "focuses on technical facts, not opinions",
    "code_examples": "working, tested examples preferred"
  },
  "examples": [
    "IEEE Computer Society articles",
    "ACM Communications articles",
    "Martin Fowler's technical blog posts"
  ]
}
```

### ❌ Fontes Proibidas

**1. Posts Opinativos**
```
❌ Blog posts pessoais sem credenciais
❌ Fóruns de discussão (Stack Overflow, Reddit)
❌ Artigos de opinião sem base técnica
❌ "Best practices" sem fundamentação
```

**2. Conteúdo Sem Autoria Clara**
```
❌ Documentos anônimos
❌ Wikis não oficiais
❌ Conteúdo agregado sem fonte original
❌ Tutoriais sem identificação do autor
```

**3. Material Promocional**
```
❌ Marketing de produtos/serviços
❌ Comparações comerciais tendenciosas
❌ Conteúdo patrocinado
❌ White papers promocionais
```

---

## Ingestion Pipeline

### Pipeline Obrigatório (7 Etapas)

```mermaid
graph TD
    A[Upload do Documento] --> B[Extração de Texto]
    B --> C[Limpeza Semântica]
    C --> D[Chunking]
    D --> E[Enriquecimento de Metadados]
    E --> F[Indexação Vetorial]
    F --> G[Quality Gates]
```

**Nenhuma etapa é opcional.**

### 1. Upload do Documento
```json
{
  "step": "DOCUMENT_UPLOAD",
  "validations": {
    "file_format": ["pdf", "html", "markdown", "txt"],
    "max_size": "50MB",
    "encoding": "UTF-8 preferred",
    "virus_scan": "mandatory"
  },
  "metadata_capture": {
    "original_filename": "required",
    "upload_timestamp": "automatic",
    "source_url": "if applicable",
    "uploader_id": "for audit trail"
  }
}
```

### 2. Extração de Texto
```json
{
  "step": "TEXT_EXTRACTION",
  "tools": {
    "pdf": "PyMuPDF or pdfplumber",
    "html": "BeautifulSoup with content extraction",
    "markdown": "direct parsing",
    "docx": "python-docx"
  },
  "quality_checks": {
    "text_completeness": "> 95% extraction success",
    "formatting_preservation": "headers, code blocks, lists",
    "character_encoding": "proper UTF-8 handling"
  }
}
```

### 3. Limpeza Semântica
```json
{
  "step": "SEMANTIC_CLEANING",
  "operations": {
    "noise_removal": ["headers", "footers", "page numbers", "ads"],
    "formatting_normalization": "consistent markdown format",
    "code_block_identification": "preserve syntax highlighting info",
    "reference_extraction": "separate citations and references"
  },
  "validation": {
    "content_integrity": "no loss of technical meaning",
    "structure_preservation": "logical document flow maintained"
  }
}
```

### 4. Chunking Strategy
```json
{
  "step": "CHUNKING",
  "parameters": {
    "target_size": "300-600 tokens",
    "overlap": "50-100 tokens",
    "boundary_respect": "semantic boundaries only",
    "concept_isolation": "never mix distinct concepts"
  },
  "rules": {
    "semantic_boundaries": [
      "section headers",
      "paragraph breaks", 
      "code block boundaries",
      "concept transitions"
    ],
    "isolation_requirements": [
      "each chunk comprehensible alone",
      "no cross-concept contamination",
      "preserve context within chunk"
    ]
  }
}
```

### 5. Enriquecimento de Metadados
```json
{
  "step": "METADATA_ENRICHMENT",
  "mandatory_fields": {
    "source_id": "unique document identifier",
    "document_title": "extracted or provided title",
    "author": "verified author information",
    "section": "document section/chapter",
    "concepts": "identified technical concepts",
    "language_context": "programming language if applicable",
    "difficulty_level": "BEGINNER|INTERMEDIATE|ADVANCED",
    "created_at": "processing timestamp"
  },
  "optional_fields": {
    "publication_date": "original publication date",
    "version": "document version if applicable",
    "tags": "additional categorization",
    "quality_score": "automated quality assessment"
  }
}
```

### 6. Indexação Vetorial
```json
{
  "step": "VECTOR_INDEXING",
  "embedding_model": "text-embedding-ada-002 or equivalent",
  "index_configuration": {
    "vector_dimensions": 1536,
    "similarity_metric": "cosine similarity",
    "index_type": "HNSW for performance",
    "batch_size": 100
  },
  "storage": {
    "vectors": "specialized vector database",
    "metadata": "PostgreSQL for structured queries",
    "full_text": "MongoDB for content search"
  }
}
```

---

## Mandatory Metadata (per chunk)

### Required Fields

```json
{
  "chunk_metadata": {
    "source_id": {
      "type": "string",
      "format": "uuid-v4",
      "description": "Unique document identifier"
    },
    "document_title": {
      "type": "string",
      "max_length": 200,
      "description": "Human-readable document title"
    },
    "author": {
      "type": "string",
      "max_length": 100,
      "description": "Verified author name(s)"
    },
    "section": {
      "type": "string",
      "max_length": 150,
      "description": "Document section/chapter/subsection"
    },
    "concepts": {
      "type": "array",
      "items": "concept_taxonomy_id",
      "description": "Mapped technical concepts"
    },
    "language_context": {
      "type": "string",
      "enum": ["csharp", "python", "java", "javascript", "language_agnostic"],
      "description": "Programming language context"
    },
    "difficulty_level": {
      "type": "string", 
      "enum": ["BEGINNER", "INTERMEDIATE", "ADVANCED"],
      "description": "Content complexity level"
    },
    "created_at": {
      "type": "datetime",
      "format": "ISO 8601",
      "description": "Processing timestamp"
    }
  }
}
```

### Validation Rules

**Chunks sem metadados completos não entram no índice.**

```javascript
function validateChunkMetadata(chunk) {
  const requiredFields = [
    'source_id', 'document_title', 'author', 
    'section', 'concepts', 'language_context', 
    'difficulty_level', 'created_at'
  ];
  
  for (const field of requiredFields) {
    if (!chunk.metadata[field]) {
      throw new ValidationError(`Missing required field: ${field}`);
    }
  }
  
  if (chunk.metadata.concepts.length === 0) {
    throw new ValidationError('At least one concept must be mapped');
  }
}
```

---

## Quality Gates

### Automatic Rejection Criteria

Um documento **DEVE** ser rejeitado se:

**1. Contradiz Conceitos Fundamentais**
```json
{
  "check": "CONCEPT_CONTRADICTION",
  "validation": {
    "cross_reference": "existing concept taxonomy",
    "conflict_detection": "automated semantic analysis",
    "threshold": "high confidence contradictions only"
  },
  "examples": [
    "Claims async/await is bad practice",
    "Recommends deprecated security patterns",
    "Contradicts language specifications"
  ]
}
```

**2. Usa Práticas Obsoletas Sem Contexto**
```json
{
  "check": "OBSOLETE_PRACTICES",
  "validation": {
    "version_awareness": "check against current standards",
    "context_requirement": "must explain historical context",
    "deprecation_flags": "identify deprecated approaches"
  },
  "examples": [
    "Recommends .NET Framework 2.0 patterns without context",
    "Uses Python 2 syntax without migration notes",
    "Suggests IE-specific JavaScript"
  ]
}
```

**3. Mistura Opinião com Instrução**
```json
{
  "check": "OPINION_CONTAMINATION",
  "validation": {
    "factual_content": "technical facts vs opinions",
    "language_analysis": "subjective vs objective language",
    "evidence_requirement": "claims must be substantiated"
  },
  "examples": [
    "X is better than Y without technical justification",
    "Personal preferences presented as best practices",
    "Unsubstantiated performance claims"
  ]
}
```

**4. Não Possui Estrutura Clara**
```json
{
  "check": "STRUCTURAL_CLARITY",
  "validation": {
    "logical_flow": "coherent progression of ideas",
    "section_organization": "clear hierarchical structure",
    "concept_separation": "distinct concepts properly separated"
  },
  "examples": [
    "Stream of consciousness writing",
    "Mixed concepts without clear boundaries",
    "No logical progression or organization"
  ]
}
```

### Quality Scoring

```javascript
function calculateQualityScore(document) {
  const factors = {
    author_credibility: 0.25,
    content_accuracy: 0.30,
    structural_clarity: 0.20,
    concept_coverage: 0.15,
    recency_relevance: 0.10
  };
  
  // Score each factor 0-1
  const scores = assessQualityFactors(document);
  
  return Object.keys(factors).reduce((total, factor) => {
    return total + (scores[factor] * factors[factor]);
  }, 0);
}
```

**Minimum Quality Threshold: 0.7**

---

## Processing Workflow

### Automated Pipeline

```python
class KnowledgeIngestionPipeline:
    def process_document(self, document_path):
        # 1. Upload validation
        self.validate_upload(document_path)
        
        # 2. Text extraction
        raw_text = self.extract_text(document_path)
        
        # 3. Semantic cleaning
        clean_text = self.clean_semantically(raw_text)
        
        # 4. Chunking
        chunks = self.create_chunks(clean_text)
        
        # 5. Metadata enrichment
        enriched_chunks = self.enrich_metadata(chunks)
        
        # 6. Quality gates
        validated_chunks = self.apply_quality_gates(enriched_chunks)
        
        # 7. Vector indexing
        self.index_chunks(validated_chunks)
        
        return self.generate_ingestion_report()
```

### Manual Review Triggers

**High-Risk Content:**
- New author (not previously validated)
- Contradictory content detected
- Low automated quality score (< 0.8)
- Complex technical concepts
- Cross-language content

### Approval Workflow

```
Automated Processing → Quality Gates → Manual Review (if needed) → Approval → Indexing
```

---

## Monitoring and Maintenance

### Ingestion Metrics

```json
{
  "ingestion_metrics": {
    "documents_processed": "daily count",
    "chunks_created": "total and per document",
    "rejection_rate": "< 10% target",
    "quality_score_avg": "> 0.8 target",
    "processing_time": "< 5 minutes per document",
    "manual_review_rate": "< 20% of documents"
  }
}
```

### Content Lifecycle

```json
{
  "content_lifecycle": {
    "review_frequency": "annual for all content",
    "obsolescence_detection": "automated version checking",
    "update_triggers": "new language versions, deprecated practices",
    "removal_criteria": "contradicts current standards"
  }
}
```

### Quality Assurance

**Continuous Monitoring:**
- User feedback on chunk relevance
- Concept mapping accuracy
- Cross-reference validation
- Performance impact assessment

**Periodic Audits:**
- Random sample quality review
- Author credential verification
- Content freshness assessment
- Concept taxonomy alignment

Este documento garante que apenas conhecimento técnico confiável e bem estruturado alimente o sistema RAG do MangaSensei.