
from docling.document_converter import (
    DocumentConverter,
    PdfFormatOption
)
from docling.datamodel.base_models import InputFormat
from docling.datamodel.pipeline_options import PdfPipelineOptions
from docling.chunking import HybridChunker


# 1. Configure PDF processing
pipeline_options = PdfPipelineOptions()
pipeline_options.do_ocr = False

converter = DocumentConverter(
    format_options={
        InputFormat.PDF: PdfFormatOption(
            pipeline_options=pipeline_options
        )
    }
)


# 2. Convert PDF
result = converter.convert("test.pdf")
document = result.document

print("PDF successfully processed!\n")


# 3. Initialize HybridChunker
chunker = HybridChunker(
    max_tokens=500,
    merge_peers=True
)


# 4. Generate chunks
chunks = list(chunker.chunk(document))

print(f"Total chunks: {len(chunks)}\n")


# 5. Display chunks and metadata
for index, chunk in enumerate(chunks):

    print("=" * 80)
    print(f"CHUNK {index}")
    print("=" * 80)

    print("\nCONTENT:")
    print(chunk.text)

    print("\nMETADATA:")
    print(chunk.meta)

    print("\nPAGE REFERENCES:")
    print(chunk.meta.doc_items)

    print("\n")


# 6. Export chunks to a text file
with open(
    "docling_chunks.txt",
    "w",
    encoding="utf-8"
) as file:

    for index, chunk in enumerate(chunks):

        file.write(f"\n{'=' * 80}\n")
        file.write(f"CHUNK {index}\n")
        file.write(f"{'=' * 80}\n\n")

        file.write("CONTENT:\n")
        file.write(chunk.text)

        file.write("\n\nMETADATA:\n")
        file.write(str(chunk.meta))

        file.write("\n\n")


print("Chunks exported to docling_chunks.txt")
