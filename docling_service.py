
from fastapi import FastAPI, UploadFile, File, HTTPException
from docling.document_converter import (
    DocumentConverter,
    PdfFormatOption
)
from docling.datamodel.base_models import InputFormat
from docling.datamodel.pipeline_options import PdfPipelineOptions
from docling.chunking import HybridChunker
import tempfile
import os

app = FastAPI()

# PDF processing configuration
pipeline_options = PdfPipelineOptions()
pipeline_options.do_ocr = False

converter = DocumentConverter(
    format_options={
        InputFormat.PDF: PdfFormatOption(
            pipeline_options=pipeline_options
        )
    }
)

# Initialize chunker
chunker = HybridChunker(
    max_tokens=500,
    merge_peers=True
)


@app.post("/extract")
async def extract_pdf(file: UploadFile = File(...)):

    if not file.filename.lower().endswith(".pdf"):
        raise HTTPException(
            status_code=400,
            detail="Only PDF files are supported."
        )

    temp_path = None

    try:
        content = await file.read()

        with tempfile.NamedTemporaryFile(
            suffix=".pdf",
            delete=False
        ) as temp_file:
            temp_file.write(content)
            temp_path = temp_file.name

        # Convert PDF
        result = converter.convert(temp_path)
        document = result.document

        # Generate chunks
        chunks = list(chunker.chunk(document))

        response_chunks = []

        for index, chunk in enumerate(chunks):

            page_numbers = sorted({
                provenance.page_no
                for item in chunk.meta.doc_items
                for provenance in item.prov
                if provenance.page_no is not None
            })

            response_chunks.append({
                "index": index,
                "content": chunk.text,
                "pageNumbers": page_numbers,
                "headings": chunk.meta.headings or [],
                "containsTable": any(
                    item.label.value == "table"
                    for item in chunk.meta.doc_items
                ),
                "containsText": any(
                    item.label.value == "text"
                    for item in chunk.meta.doc_items
                )
            })

        return {
            "chunks": response_chunks
        }

    except Exception as exception:
        raise HTTPException(
            status_code=500,
            detail=str(exception)
        )

    finally:
        if temp_path and os.path.exists(temp_path):
            os.remove(temp_path)
