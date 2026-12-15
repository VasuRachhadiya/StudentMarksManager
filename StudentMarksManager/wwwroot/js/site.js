(() => {
    "use strict";

    const PASS_SUBJECT_THRESHOLD = 35;
    const PASS_OVERALL_THRESHOLD = 40;

    function compareRollNumbers(a, b) {
        const rollA = String(a || "").trim();
        const rollB = String(b || "").trim();
        const isNumA = /^\d+$/.test(rollA);
        const isNumB = /^\d+$/.test(rollB);

        if (isNumA && isNumB) {
            return Number(rollA) - Number(rollB);
        }
        if (isNumA !== isNumB) {
            return isNumA ? -1 : 1;
        }
        return rollA.localeCompare(rollB, undefined, { numeric: true, sensitivity: "base" });
    }

    function updateLivePreview(container) {
        if (!container) return;

        const markInputs = Array.from(container.querySelectorAll(".js-mark-input"));
        const previewEl = container.querySelector(".js-live-preview");
        if (!markInputs.length || !previewEl) return;

        let totalObtained = 0;
        let totalMax = 0;
        let allSubjectsPass = true;
        let hasInvalidInput = false;

        markInputs.forEach((input) => {
            const tile = input.closest(".subject-input-tile");
            const badge = tile ? tile.querySelector(".js-subject-indicator") : null;
            const maxVal = Number(input.dataset.maxMarks || 100);
            const raw = input.value.trim();
            const num = raw === "" ? NaN : Number(raw);

            if (Number.isNaN(num) || num < 0 || num > maxVal) {
                hasInvalidInput = true;
                if (tile) tile.classList.add("is-low-mark");
                if (badge) {
                    badge.textContent = "0–100";
                    badge.className = "subject-badge-mini js-subject-indicator bg-warning-subtle text-warning-emphasis";
                }
                return;
            }

            totalObtained += num;
            totalMax += maxVal;

            if (num < PASS_SUBJECT_THRESHOLD) {
                allSubjectsPass = false;
                if (tile) tile.classList.add("is-low-mark");
                if (badge) {
                    badge.textContent = "< 35";
                    badge.className = "subject-badge-mini js-subject-indicator bg-danger-subtle text-danger";
                }
            } else {
                if (tile) tile.classList.remove("is-low-mark");
                if (badge) {
                    badge.textContent = "OK";
                    badge.className = "subject-badge-mini js-subject-indicator bg-success-subtle text-success";
                }
            }
        });

        const totalEl = previewEl.querySelector(".js-preview-total");
        const pctEl = previewEl.querySelector(".js-preview-percentage");
        const statusEl = previewEl.querySelector(".js-preview-status");

        if (hasInvalidInput || totalMax <= 0) {
            if (totalEl) totalEl.textContent = "—";
            if (pctEl) pctEl.textContent = "—";
            if (statusEl) {
                statusEl.textContent = "Invalid";
                statusEl.className = "status-badge bg-warning-subtle text-warning-emphasis js-preview-status";
            }
            return;
        }

        const pct = Math.round((totalObtained / totalMax) * 10000) / 100;
        const isPass = allSubjectsPass && pct >= PASS_OVERALL_THRESHOLD;

        if (totalEl) totalEl.textContent = `${totalObtained} / ${totalMax}`;
        if (pctEl) pctEl.textContent = `${pct.toFixed(2)}%`;
        if (statusEl) {
            statusEl.textContent = isPass ? "Pass" : "Fail";
            statusEl.className = `status-badge js-preview-status ${isPass ? "status-badge-pass" : "status-badge-fail"}`;
        }
    }

    function wireMarkInputs(root) {
        root.querySelectorAll(".js-mark-input").forEach((input) => {
            if (input.dataset.bound === "true") return;
            input.dataset.bound = "true";

            input.addEventListener("focus", () => {
                input.select();
            });

            input.addEventListener("input", () => {
                const formScope = input.closest("form");
                updateLivePreview(formScope);
            });
        });

        root.querySelectorAll("form").forEach((form) => {
            if (form.querySelector(".js-live-preview")) {
                updateLivePreview(form);
                form.addEventListener("reset", () => {
                    window.setTimeout(() => updateLivePreview(form), 0);
                });
            }
        });
    }

    function wireTableFiltering() {
        const tableBody = document.getElementById("studentsTableBody");
        if (!tableBody) return;

        const searchInput = document.getElementById("studentSearchInput");
        const sortSelect = document.getElementById("studentSortSelect");
        const filterButtons = Array.from(document.querySelectorAll(".js-status-filter"));
        const emptyFilterState = document.getElementById("emptyFilterRow");
        const visibleCountLabel = document.getElementById("visibleRecordCount");

        let activeStatus = "all";

        function applyFiltersAndSort() {
            const query = (searchInput?.value || "").trim().toLowerCase();
            const sortBy = sortSelect?.value || "default";
            const rows = Array.from(tableBody.querySelectorAll("tr.js-student-row"));

            rows.sort((a, b) => {
                if (sortBy === "pct-desc") {
                    return Number(b.dataset.percentage) - Number(a.dataset.percentage);
                }
                if (sortBy === "pct-asc") {
                    return Number(a.dataset.percentage) - Number(b.dataset.percentage);
                }
                if (sortBy === "name-asc") {
                    return (a.dataset.name || "").localeCompare(b.dataset.name || "");
                }
                return compareRollNumbers(a.dataset.roll, b.dataset.roll);
            });

            let visibleCount = 0;
            rows.forEach((row) => {
                tableBody.appendChild(row);
                const name = (row.dataset.name || "").toLowerCase();
                const roll = (row.dataset.roll || "").toLowerCase();
                const status = (row.dataset.status || "").toLowerCase();

                const matchesSearch = !query || name.includes(query) || roll.includes(query);
                const matchesStatus = activeStatus === "all" || status === activeStatus;
                const isVisible = matchesSearch && matchesStatus;

                row.classList.toggle("d-none", !isVisible);
                if (isVisible) visibleCount++;
            });

            if (emptyFilterState) {
                tableBody.appendChild(emptyFilterState);
                emptyFilterState.classList.toggle("d-none", visibleCount > 0 || rows.length === 0);
            }

            if (visibleCountLabel) {
                visibleCountLabel.textContent = `${visibleCount} of ${rows.length} shown`;
            }
        }

        searchInput?.addEventListener("input", applyFiltersAndSort);
        sortSelect?.addEventListener("change", applyFiltersAndSort);
        filterButtons.forEach((btn) => {
            btn.addEventListener("click", () => {
                filterButtons.forEach((b) => b.classList.remove("active"));
                btn.classList.add("active");
                activeStatus = (btn.dataset.filter || "all").toLowerCase();
                applyFiltersAndSort();
            });
        });
    }

    function wireEditModal() {
        const modalEl = document.getElementById("editStudentModal");
        if (!modalEl || typeof bootstrap === "undefined") return;

        const editModal = new bootstrap.Modal(modalEl);
        const editForm = document.getElementById("editStudentForm");
        const idInput = document.getElementById("editStudentId");
        const nameInput = document.getElementById("editStudentName");
        const rollInput = document.getElementById("editStudentRoll");
        const subjectsGrid = document.getElementById("editSubjectsGrid");
        const titleSubtitle = document.getElementById("editModalSubtitle");

        document.querySelectorAll(".js-open-edit-modal").forEach((trigger) => {
            trigger.addEventListener("click", (event) => {
                event.preventDefault();

                const id = trigger.dataset.id;
                const name = trigger.dataset.name || "";
                const roll = trigger.dataset.roll || "";
                const subjects = JSON.parse(trigger.dataset.subjects || "[]");

                editForm.action = `/StudentMarks/Edit/${encodeURIComponent(id)}`;
                idInput.value = id;
                nameInput.value = name;
                rollInput.value = roll;
                if (titleSubtitle) {
                    titleSubtitle.textContent = `${name} • Roll No. ${roll}`;
                }

                subjectsGrid.innerHTML = "";
                subjects.forEach((sub, idx) => {
                    const col = document.createElement("div");
                    col.className = "col-12 col-sm-6";

                    const subjectName = String(sub.subjectName ?? sub.SubjectName ?? "");
                    const marksObtained = Number(sub.marksObtained ?? sub.MarksObtained ?? 0);
                    const maxMarks = Number(sub.maxMarks ?? sub.MaxMarks ?? 100);

                    col.innerHTML = `
                        <div class="subject-input-tile h-100">
                            <input type="hidden" name="Subjects[${idx}].SubjectName" value="" />
                            <input type="hidden" name="Subjects[${idx}].MaxMarks" value="${maxMarks}" />
                            <div class="d-flex justify-content-between align-items-center mb-2">
                                <label class="form-label fw-semibold mb-0" for="Edit_Subjects_${idx}__MarksObtained"></label>
                                <span class="subject-badge-mini js-subject-indicator bg-success-subtle text-success">OK</span>
                            </div>
                            <div class="input-group">
                                <input type="number"
                                       min="0"
                                       max="${maxMarks}"
                                       required
                                       data-val="true"
                                       data-val-required="Marks obtained is required."
                                       data-val-range="Marks must be between 0 and 100."
                                       data-val-range-min="0"
                                       data-val-range-max="100"
                                       data-max-marks="${maxMarks}"
                                       class="form-control font-mono js-mark-input"
                                       id="Edit_Subjects_${idx}__MarksObtained"
                                       name="Subjects[${idx}].MarksObtained"
                                       value="${marksObtained}" />
                                <span class="input-group-text text-muted font-mono">/ ${maxMarks}</span>
                            </div>
                            <span class="text-danger small d-block mt-1 field-validation-valid"
                                  data-valmsg-for="Subjects[${idx}].MarksObtained"
                                  data-valmsg-replace="true"></span>
                        </div>
                    `;

                    col.querySelector(`input[name="Subjects[${idx}].SubjectName"]`).value = subjectName;
                    col.querySelector("label").textContent = subjectName;
                    subjectsGrid.appendChild(col);
                });

                wireMarkInputs(editForm);

                if (window.jQuery && $.validator && $.validator.unobtrusive) {
                    const $form = $(editForm);
                    $form.removeData("validator").removeData("unobtrusiveValidation");
                    $.validator.unobtrusive.parse($form);
                }

                editModal.show();
            });
        });
    }

    function wireDeleteModal() {
        const modalEl = document.getElementById("deleteStudentModal");
        if (!modalEl || typeof bootstrap === "undefined") return;

        const deleteModal = new bootstrap.Modal(modalEl);
        const deleteForm = document.getElementById("deleteStudentForm");
        const targetLabel = document.getElementById("deleteTargetLabel");

        document.querySelectorAll(".js-open-delete-modal").forEach((trigger) => {
            trigger.addEventListener("click", (event) => {
                event.preventDefault();
                const id = trigger.dataset.id;
                const name = trigger.dataset.name || "";
                const roll = trigger.dataset.roll || "";

                deleteForm.action = `/StudentMarks/Delete/${encodeURIComponent(id)}`;
                if (targetLabel) {
                    targetLabel.textContent = `${name} (Roll No: ${roll})`;
                }

                deleteModal.show();
            });
        });
    }

    function wirePrintButtons() {
        document.querySelectorAll(".js-print-report").forEach((button) => {
            button.addEventListener("click", () => {
                window.print();
            });
        });
    }

    document.addEventListener("DOMContentLoaded", () => {
        wireMarkInputs(document);
        wireTableFiltering();
        wireEditModal();
        wireDeleteModal();
        wirePrintButtons();
    });
})();
